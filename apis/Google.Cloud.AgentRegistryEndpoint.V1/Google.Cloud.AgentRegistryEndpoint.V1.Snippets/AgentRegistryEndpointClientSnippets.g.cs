// Copyright 2026 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     https://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

// Generated code. DO NOT EDIT!

namespace GoogleCSharpSnippets
{
    using Google.Api.Gax;
    using Google.Cloud.AgentRegistry.V1;
    using Google.Cloud.AgentRegistryEndpoint.V1;
    using System;
    using System.Threading.Tasks;

    /// <summary>Generated snippets.</summary>
    public sealed class AllGeneratedAgentRegistryEndpointClientSnippets
    {
        /// <summary>Snippet for GetAiApplicationMcpServer</summary>
        public void GetAiApplicationMcpServerRequestObject()
        {
            // Snippet: GetAiApplicationMcpServer(GetAiApplicationMcpServerRequest, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            GetAiApplicationMcpServerRequest request = new GetAiApplicationMcpServerRequest { Name = "", };
            // Make the request
            McpServer response = agentRegistryEndpointClient.GetAiApplicationMcpServer(request);
            // End snippet
        }

        /// <summary>Snippet for GetAiApplicationMcpServerAsync</summary>
        public async Task GetAiApplicationMcpServerRequestObjectAsync()
        {
            // Snippet: GetAiApplicationMcpServerAsync(GetAiApplicationMcpServerRequest, CallSettings)
            // Additional: GetAiApplicationMcpServerAsync(GetAiApplicationMcpServerRequest, CancellationToken)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            GetAiApplicationMcpServerRequest request = new GetAiApplicationMcpServerRequest { Name = "", };
            // Make the request
            McpServer response = await agentRegistryEndpointClient.GetAiApplicationMcpServerAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetAiApplicationMcpServer</summary>
        public void GetAiApplicationMcpServer()
        {
            // Snippet: GetAiApplicationMcpServer(string, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            string name = "";
            // Make the request
            McpServer response = agentRegistryEndpointClient.GetAiApplicationMcpServer(name);
            // End snippet
        }

        /// <summary>Snippet for GetAiApplicationMcpServerAsync</summary>
        public async Task GetAiApplicationMcpServerAsync()
        {
            // Snippet: GetAiApplicationMcpServerAsync(string, CallSettings)
            // Additional: GetAiApplicationMcpServerAsync(string, CancellationToken)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            string name = "";
            // Make the request
            McpServer response = await agentRegistryEndpointClient.GetAiApplicationMcpServerAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetAiApplicationEndpoint</summary>
        public void GetAiApplicationEndpointRequestObject()
        {
            // Snippet: GetAiApplicationEndpoint(GetAiApplicationEndpointRequest, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            GetAiApplicationEndpointRequest request = new GetAiApplicationEndpointRequest { Name = "", };
            // Make the request
            Endpoint response = agentRegistryEndpointClient.GetAiApplicationEndpoint(request);
            // End snippet
        }

        /// <summary>Snippet for GetAiApplicationEndpointAsync</summary>
        public async Task GetAiApplicationEndpointRequestObjectAsync()
        {
            // Snippet: GetAiApplicationEndpointAsync(GetAiApplicationEndpointRequest, CallSettings)
            // Additional: GetAiApplicationEndpointAsync(GetAiApplicationEndpointRequest, CancellationToken)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            GetAiApplicationEndpointRequest request = new GetAiApplicationEndpointRequest { Name = "", };
            // Make the request
            Endpoint response = await agentRegistryEndpointClient.GetAiApplicationEndpointAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetAiApplicationEndpoint</summary>
        public void GetAiApplicationEndpoint()
        {
            // Snippet: GetAiApplicationEndpoint(string, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            string name = "";
            // Make the request
            Endpoint response = agentRegistryEndpointClient.GetAiApplicationEndpoint(name);
            // End snippet
        }

        /// <summary>Snippet for GetAiApplicationEndpointAsync</summary>
        public async Task GetAiApplicationEndpointAsync()
        {
            // Snippet: GetAiApplicationEndpointAsync(string, CallSettings)
            // Additional: GetAiApplicationEndpointAsync(string, CancellationToken)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            string name = "";
            // Make the request
            Endpoint response = await agentRegistryEndpointClient.GetAiApplicationEndpointAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationAgents</summary>
        public void ListAiApplicationAgentsRequestObject()
        {
            // Snippet: ListAiApplicationAgents(ListAiApplicationAgentsRequest, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            ListAiApplicationAgentsRequest request = new ListAiApplicationAgentsRequest { Parent = "", };
            // Make the request
            PagedEnumerable<ListAiApplicationAgentsResponse, Agent> response = agentRegistryEndpointClient.ListAiApplicationAgents(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Agent item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAiApplicationAgentsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Agent item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Agent> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Agent item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationAgentsAsync</summary>
        public async Task ListAiApplicationAgentsRequestObjectAsync()
        {
            // Snippet: ListAiApplicationAgentsAsync(ListAiApplicationAgentsRequest, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            ListAiApplicationAgentsRequest request = new ListAiApplicationAgentsRequest { Parent = "", };
            // Make the request
            PagedAsyncEnumerable<ListAiApplicationAgentsResponse, Agent> response = agentRegistryEndpointClient.ListAiApplicationAgentsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Agent item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAiApplicationAgentsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Agent item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Agent> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Agent item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationAgents</summary>
        public void ListAiApplicationAgents()
        {
            // Snippet: ListAiApplicationAgents(string, string, int?, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            string parent = "";
            // Make the request
            PagedEnumerable<ListAiApplicationAgentsResponse, Agent> response = agentRegistryEndpointClient.ListAiApplicationAgents(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Agent item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAiApplicationAgentsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Agent item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Agent> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Agent item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationAgentsAsync</summary>
        public async Task ListAiApplicationAgentsAsync()
        {
            // Snippet: ListAiApplicationAgentsAsync(string, string, int?, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "";
            // Make the request
            PagedAsyncEnumerable<ListAiApplicationAgentsResponse, Agent> response = agentRegistryEndpointClient.ListAiApplicationAgentsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Agent item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAiApplicationAgentsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Agent item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Agent> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Agent item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationMcpServers</summary>
        public void ListAiApplicationMcpServersRequestObject()
        {
            // Snippet: ListAiApplicationMcpServers(ListAiApplicationMcpServersRequest, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            ListAiApplicationMcpServersRequest request = new ListAiApplicationMcpServersRequest { Parent = "", };
            // Make the request
            PagedEnumerable<ListAiApplicationMcpServersResponse, McpServer> response = agentRegistryEndpointClient.ListAiApplicationMcpServers(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (McpServer item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAiApplicationMcpServersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (McpServer item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<McpServer> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (McpServer item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationMcpServersAsync</summary>
        public async Task ListAiApplicationMcpServersRequestObjectAsync()
        {
            // Snippet: ListAiApplicationMcpServersAsync(ListAiApplicationMcpServersRequest, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            ListAiApplicationMcpServersRequest request = new ListAiApplicationMcpServersRequest { Parent = "", };
            // Make the request
            PagedAsyncEnumerable<ListAiApplicationMcpServersResponse, McpServer> response = agentRegistryEndpointClient.ListAiApplicationMcpServersAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (McpServer item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAiApplicationMcpServersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (McpServer item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<McpServer> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (McpServer item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationMcpServers</summary>
        public void ListAiApplicationMcpServers()
        {
            // Snippet: ListAiApplicationMcpServers(string, string, int?, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            string parent = "";
            // Make the request
            PagedEnumerable<ListAiApplicationMcpServersResponse, McpServer> response = agentRegistryEndpointClient.ListAiApplicationMcpServers(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (McpServer item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAiApplicationMcpServersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (McpServer item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<McpServer> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (McpServer item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationMcpServersAsync</summary>
        public async Task ListAiApplicationMcpServersAsync()
        {
            // Snippet: ListAiApplicationMcpServersAsync(string, string, int?, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "";
            // Make the request
            PagedAsyncEnumerable<ListAiApplicationMcpServersResponse, McpServer> response = agentRegistryEndpointClient.ListAiApplicationMcpServersAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (McpServer item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAiApplicationMcpServersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (McpServer item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<McpServer> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (McpServer item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationEndpoints</summary>
        public void ListAiApplicationEndpointsRequestObject()
        {
            // Snippet: ListAiApplicationEndpoints(ListAiApplicationEndpointsRequest, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            ListAiApplicationEndpointsRequest request = new ListAiApplicationEndpointsRequest { Parent = "", };
            // Make the request
            PagedEnumerable<ListAiApplicationEndpointsResponse, Endpoint> response = agentRegistryEndpointClient.ListAiApplicationEndpoints(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAiApplicationEndpointsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Endpoint item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Endpoint> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Endpoint item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationEndpointsAsync</summary>
        public async Task ListAiApplicationEndpointsRequestObjectAsync()
        {
            // Snippet: ListAiApplicationEndpointsAsync(ListAiApplicationEndpointsRequest, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            ListAiApplicationEndpointsRequest request = new ListAiApplicationEndpointsRequest { Parent = "", };
            // Make the request
            PagedAsyncEnumerable<ListAiApplicationEndpointsResponse, Endpoint> response = agentRegistryEndpointClient.ListAiApplicationEndpointsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAiApplicationEndpointsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Endpoint item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Endpoint> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Endpoint item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationEndpoints</summary>
        public void ListAiApplicationEndpoints()
        {
            // Snippet: ListAiApplicationEndpoints(string, string, int?, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = AgentRegistryEndpointClient.Create();
            // Initialize request argument(s)
            string parent = "";
            // Make the request
            PagedEnumerable<ListAiApplicationEndpointsResponse, Endpoint> response = agentRegistryEndpointClient.ListAiApplicationEndpoints(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAiApplicationEndpointsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Endpoint item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Endpoint> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Endpoint item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAiApplicationEndpointsAsync</summary>
        public async Task ListAiApplicationEndpointsAsync()
        {
            // Snippet: ListAiApplicationEndpointsAsync(string, string, int?, CallSettings)
            // Create client
            AgentRegistryEndpointClient agentRegistryEndpointClient = await AgentRegistryEndpointClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "";
            // Make the request
            PagedAsyncEnumerable<ListAiApplicationEndpointsResponse, Endpoint> response = agentRegistryEndpointClient.ListAiApplicationEndpointsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAiApplicationEndpointsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Endpoint item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Endpoint> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Endpoint item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }
    }
}
