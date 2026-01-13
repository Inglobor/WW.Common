/*
 * Copyright 2025 Inglobor
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WW.Radium.Common.Components
{
    /// <summary>
    /// Host wrapper for hosted components.
    /// </summary>
    public class ComponentHostContext
    {
        public string ID { get; private set; }

        /// <summary>
        /// List of IDs of components this component depends on.
        /// </summary>
        public HashSet<string> Dependencies { get; private set; } = new HashSet<string>();

        private readonly Func<ComponentBase> m_Constructor;
        private Task? m_SetupTask;
        private readonly List<ComponentHostContext> m_SetupComponents = new();

        private object Lock => m_SetupComponents;

        public ComponentBase? Component { get; private set; }

        public ComponentHostContext(string id, Func<ComponentBase> constructor)
        {
            ID = id;

            m_Constructor = constructor;
        }

        public void AddDependency(string id)
        {
            Dependencies.Add(id);
        }

        public void InitializeConstruction(List<ComponentHostContext> contexts)
        {
            lock (Lock)
            {
                m_SetupComponents.AddRange(contexts.Where(item => Dependencies.Contains(item.ID)));
                m_SetupTask = new Task(() => Construct());
            }
        }

        private void Construct()
        {
            List<ComponentHostContext> depended;

            lock (Lock)
            {
                depended = m_SetupComponents.ToList();
            }

            depended.ForEach(context => context.WaitForSetup());

            var component = m_Constructor.Invoke();

            lock (Lock)
            {
                m_SetupComponents.Clear();
                m_SetupTask = null;

                Component = component;
            }
        }

        public void InitializeDisposal(List<ComponentHostContext> contexts)
        {
            lock (Lock)
            {
                if (m_SetupTask != null)
                {
                    throw new InvalidOperationException("Async maintenance task exists already");
                }

                m_SetupComponents.AddRange(contexts.Where(item => item.Dependencies.Contains(ID)));
                m_SetupTask = new Task(() => Terminate());
            }
        }

        private void Terminate()
        {
            List<ComponentHostContext> depended;
            ComponentBase? component;

            lock (Lock)
            {
                depended = m_SetupComponents.ToList();
                component = Component;

                Component = null;
            }

            depended.ForEach(context => context.WaitForSetup());
            component?.Dispose();

            lock (Lock)
            {
                m_SetupComponents.Clear();
                m_SetupTask = null;
            }
        }

        public void BeginSetup()
        {
            Task? task;

            lock (Lock)
            {
                task = m_SetupTask;
            }

            task?.Start();
        }

        public void WaitForSetup()
        {
            Task? task;

            lock (Lock)
            {
                task = m_SetupTask;
            }

            task?.Wait();
        }
    }
}
