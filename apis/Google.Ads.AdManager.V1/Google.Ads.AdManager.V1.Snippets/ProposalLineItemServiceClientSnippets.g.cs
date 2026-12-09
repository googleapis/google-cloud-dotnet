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
    using Google.Ads.AdManager.V1;
    using Google.Api.Gax;
    using Google.Protobuf.WellKnownTypes;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>Generated snippets.</summary>
    public sealed class AllGeneratedProposalLineItemServiceClientSnippets
    {
        /// <summary>Snippet for GetProposalLineItem</summary>
        public void GetProposalLineItemRequestObject()
        {
            // Snippet: GetProposalLineItem(GetProposalLineItemRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            GetProposalLineItemRequest request = new GetProposalLineItemRequest
            {
                ProposalLineItemName = ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            ProposalLineItem response = proposalLineItemServiceClient.GetProposalLineItem(request);
            // End snippet
        }

        /// <summary>Snippet for GetProposalLineItemAsync</summary>
        public async Task GetProposalLineItemRequestObjectAsync()
        {
            // Snippet: GetProposalLineItemAsync(GetProposalLineItemRequest, CallSettings)
            // Additional: GetProposalLineItemAsync(GetProposalLineItemRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            GetProposalLineItemRequest request = new GetProposalLineItemRequest
            {
                ProposalLineItemName = ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            ProposalLineItem response = await proposalLineItemServiceClient.GetProposalLineItemAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetProposalLineItem</summary>
        public void GetProposalLineItem()
        {
            // Snippet: GetProposalLineItem(string, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]";
            // Make the request
            ProposalLineItem response = proposalLineItemServiceClient.GetProposalLineItem(name);
            // End snippet
        }

        /// <summary>Snippet for GetProposalLineItemAsync</summary>
        public async Task GetProposalLineItemAsync()
        {
            // Snippet: GetProposalLineItemAsync(string, CallSettings)
            // Additional: GetProposalLineItemAsync(string, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]";
            // Make the request
            ProposalLineItem response = await proposalLineItemServiceClient.GetProposalLineItemAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetProposalLineItem</summary>
        public void GetProposalLineItemResourceNames()
        {
            // Snippet: GetProposalLineItem(ProposalLineItemName, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            ProposalLineItemName name = ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]");
            // Make the request
            ProposalLineItem response = proposalLineItemServiceClient.GetProposalLineItem(name);
            // End snippet
        }

        /// <summary>Snippet for GetProposalLineItemAsync</summary>
        public async Task GetProposalLineItemResourceNamesAsync()
        {
            // Snippet: GetProposalLineItemAsync(ProposalLineItemName, CallSettings)
            // Additional: GetProposalLineItemAsync(ProposalLineItemName, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            ProposalLineItemName name = ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]");
            // Make the request
            ProposalLineItem response = await proposalLineItemServiceClient.GetProposalLineItemAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListProposalLineItems</summary>
        public void ListProposalLineItemsRequestObject()
        {
            // Snippet: ListProposalLineItems(ListProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            ListProposalLineItemsRequest request = new ListProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedEnumerable<ListProposalLineItemsResponse, ProposalLineItem> response = proposalLineItemServiceClient.ListProposalLineItems(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ProposalLineItem item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListProposalLineItemsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ProposalLineItem item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ProposalLineItem> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ProposalLineItem item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListProposalLineItemsAsync</summary>
        public async Task ListProposalLineItemsRequestObjectAsync()
        {
            // Snippet: ListProposalLineItemsAsync(ListProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            ListProposalLineItemsRequest request = new ListProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedAsyncEnumerable<ListProposalLineItemsResponse, ProposalLineItem> response = proposalLineItemServiceClient.ListProposalLineItemsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ProposalLineItem item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListProposalLineItemsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ProposalLineItem item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ProposalLineItem> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ProposalLineItem item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListProposalLineItems</summary>
        public void ListProposalLineItems()
        {
            // Snippet: ListProposalLineItems(string, string, int?, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedEnumerable<ListProposalLineItemsResponse, ProposalLineItem> response = proposalLineItemServiceClient.ListProposalLineItems(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ProposalLineItem item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListProposalLineItemsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ProposalLineItem item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ProposalLineItem> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ProposalLineItem item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListProposalLineItemsAsync</summary>
        public async Task ListProposalLineItemsAsync()
        {
            // Snippet: ListProposalLineItemsAsync(string, string, int?, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedAsyncEnumerable<ListProposalLineItemsResponse, ProposalLineItem> response = proposalLineItemServiceClient.ListProposalLineItemsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ProposalLineItem item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListProposalLineItemsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ProposalLineItem item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ProposalLineItem> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ProposalLineItem item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListProposalLineItems</summary>
        public void ListProposalLineItemsResourceNames()
        {
            // Snippet: ListProposalLineItems(NetworkName, string, int?, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedEnumerable<ListProposalLineItemsResponse, ProposalLineItem> response = proposalLineItemServiceClient.ListProposalLineItems(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ProposalLineItem item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListProposalLineItemsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ProposalLineItem item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ProposalLineItem> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ProposalLineItem item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListProposalLineItemsAsync</summary>
        public async Task ListProposalLineItemsResourceNamesAsync()
        {
            // Snippet: ListProposalLineItemsAsync(NetworkName, string, int?, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedAsyncEnumerable<ListProposalLineItemsResponse, ProposalLineItem> response = proposalLineItemServiceClient.ListProposalLineItemsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ProposalLineItem item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListProposalLineItemsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ProposalLineItem item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ProposalLineItem> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ProposalLineItem item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for CreateProposalLineItem</summary>
        public void CreateProposalLineItemRequestObject()
        {
            // Snippet: CreateProposalLineItem(CreateProposalLineItemRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            CreateProposalLineItemRequest request = new CreateProposalLineItemRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItem = new ProposalLineItem(),
            };
            // Make the request
            ProposalLineItem response = proposalLineItemServiceClient.CreateProposalLineItem(request);
            // End snippet
        }

        /// <summary>Snippet for CreateProposalLineItemAsync</summary>
        public async Task CreateProposalLineItemRequestObjectAsync()
        {
            // Snippet: CreateProposalLineItemAsync(CreateProposalLineItemRequest, CallSettings)
            // Additional: CreateProposalLineItemAsync(CreateProposalLineItemRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            CreateProposalLineItemRequest request = new CreateProposalLineItemRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItem = new ProposalLineItem(),
            };
            // Make the request
            ProposalLineItem response = await proposalLineItemServiceClient.CreateProposalLineItemAsync(request);
            // End snippet
        }

        /// <summary>Snippet for CreateProposalLineItem</summary>
        public void CreateProposalLineItem()
        {
            // Snippet: CreateProposalLineItem(string, ProposalLineItem, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            ProposalLineItem proposalLineItem = new ProposalLineItem();
            // Make the request
            ProposalLineItem response = proposalLineItemServiceClient.CreateProposalLineItem(parent, proposalLineItem);
            // End snippet
        }

        /// <summary>Snippet for CreateProposalLineItemAsync</summary>
        public async Task CreateProposalLineItemAsync()
        {
            // Snippet: CreateProposalLineItemAsync(string, ProposalLineItem, CallSettings)
            // Additional: CreateProposalLineItemAsync(string, ProposalLineItem, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            ProposalLineItem proposalLineItem = new ProposalLineItem();
            // Make the request
            ProposalLineItem response = await proposalLineItemServiceClient.CreateProposalLineItemAsync(parent, proposalLineItem);
            // End snippet
        }

        /// <summary>Snippet for CreateProposalLineItem</summary>
        public void CreateProposalLineItemResourceNames()
        {
            // Snippet: CreateProposalLineItem(NetworkName, ProposalLineItem, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            ProposalLineItem proposalLineItem = new ProposalLineItem();
            // Make the request
            ProposalLineItem response = proposalLineItemServiceClient.CreateProposalLineItem(parent, proposalLineItem);
            // End snippet
        }

        /// <summary>Snippet for CreateProposalLineItemAsync</summary>
        public async Task CreateProposalLineItemResourceNamesAsync()
        {
            // Snippet: CreateProposalLineItemAsync(NetworkName, ProposalLineItem, CallSettings)
            // Additional: CreateProposalLineItemAsync(NetworkName, ProposalLineItem, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            ProposalLineItem proposalLineItem = new ProposalLineItem();
            // Make the request
            ProposalLineItem response = await proposalLineItemServiceClient.CreateProposalLineItemAsync(parent, proposalLineItem);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateProposalLineItems</summary>
        public void BatchCreateProposalLineItemsRequestObject()
        {
            // Snippet: BatchCreateProposalLineItems(BatchCreateProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            BatchCreateProposalLineItemsRequest request = new BatchCreateProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Requests =
                {
                    new CreateProposalLineItemRequest(),
                },
            };
            // Make the request
            BatchCreateProposalLineItemsResponse response = proposalLineItemServiceClient.BatchCreateProposalLineItems(request);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateProposalLineItemsAsync</summary>
        public async Task BatchCreateProposalLineItemsRequestObjectAsync()
        {
            // Snippet: BatchCreateProposalLineItemsAsync(BatchCreateProposalLineItemsRequest, CallSettings)
            // Additional: BatchCreateProposalLineItemsAsync(BatchCreateProposalLineItemsRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchCreateProposalLineItemsRequest request = new BatchCreateProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Requests =
                {
                    new CreateProposalLineItemRequest(),
                },
            };
            // Make the request
            BatchCreateProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchCreateProposalLineItemsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateProposalLineItems</summary>
        public void BatchCreateProposalLineItems()
        {
            // Snippet: BatchCreateProposalLineItems(string, IEnumerable<CreateProposalLineItemRequest>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<CreateProposalLineItemRequest> requests = new CreateProposalLineItemRequest[]
            {
                new CreateProposalLineItemRequest(),
            };
            // Make the request
            BatchCreateProposalLineItemsResponse response = proposalLineItemServiceClient.BatchCreateProposalLineItems(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateProposalLineItemsAsync</summary>
        public async Task BatchCreateProposalLineItemsAsync()
        {
            // Snippet: BatchCreateProposalLineItemsAsync(string, IEnumerable<CreateProposalLineItemRequest>, CallSettings)
            // Additional: BatchCreateProposalLineItemsAsync(string, IEnumerable<CreateProposalLineItemRequest>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<CreateProposalLineItemRequest> requests = new CreateProposalLineItemRequest[]
            {
                new CreateProposalLineItemRequest(),
            };
            // Make the request
            BatchCreateProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchCreateProposalLineItemsAsync(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateProposalLineItems</summary>
        public void BatchCreateProposalLineItemsResourceNames()
        {
            // Snippet: BatchCreateProposalLineItems(NetworkName, IEnumerable<CreateProposalLineItemRequest>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<CreateProposalLineItemRequest> requests = new CreateProposalLineItemRequest[]
            {
                new CreateProposalLineItemRequest(),
            };
            // Make the request
            BatchCreateProposalLineItemsResponse response = proposalLineItemServiceClient.BatchCreateProposalLineItems(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateProposalLineItemsAsync</summary>
        public async Task BatchCreateProposalLineItemsResourceNamesAsync()
        {
            // Snippet: BatchCreateProposalLineItemsAsync(NetworkName, IEnumerable<CreateProposalLineItemRequest>, CallSettings)
            // Additional: BatchCreateProposalLineItemsAsync(NetworkName, IEnumerable<CreateProposalLineItemRequest>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<CreateProposalLineItemRequest> requests = new CreateProposalLineItemRequest[]
            {
                new CreateProposalLineItemRequest(),
            };
            // Make the request
            BatchCreateProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchCreateProposalLineItemsAsync(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for UpdateProposalLineItem</summary>
        public void UpdateProposalLineItemRequestObject()
        {
            // Snippet: UpdateProposalLineItem(UpdateProposalLineItemRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            UpdateProposalLineItemRequest request = new UpdateProposalLineItemRequest
            {
                ProposalLineItem = new ProposalLineItem(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            ProposalLineItem response = proposalLineItemServiceClient.UpdateProposalLineItem(request);
            // End snippet
        }

        /// <summary>Snippet for UpdateProposalLineItemAsync</summary>
        public async Task UpdateProposalLineItemRequestObjectAsync()
        {
            // Snippet: UpdateProposalLineItemAsync(UpdateProposalLineItemRequest, CallSettings)
            // Additional: UpdateProposalLineItemAsync(UpdateProposalLineItemRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            UpdateProposalLineItemRequest request = new UpdateProposalLineItemRequest
            {
                ProposalLineItem = new ProposalLineItem(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            ProposalLineItem response = await proposalLineItemServiceClient.UpdateProposalLineItemAsync(request);
            // End snippet
        }

        /// <summary>Snippet for UpdateProposalLineItem</summary>
        public void UpdateProposalLineItem()
        {
            // Snippet: UpdateProposalLineItem(ProposalLineItem, FieldMask, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            ProposalLineItem proposalLineItem = new ProposalLineItem();
            FieldMask updateMask = new FieldMask();
            // Make the request
            ProposalLineItem response = proposalLineItemServiceClient.UpdateProposalLineItem(proposalLineItem, updateMask);
            // End snippet
        }

        /// <summary>Snippet for UpdateProposalLineItemAsync</summary>
        public async Task UpdateProposalLineItemAsync()
        {
            // Snippet: UpdateProposalLineItemAsync(ProposalLineItem, FieldMask, CallSettings)
            // Additional: UpdateProposalLineItemAsync(ProposalLineItem, FieldMask, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            ProposalLineItem proposalLineItem = new ProposalLineItem();
            FieldMask updateMask = new FieldMask();
            // Make the request
            ProposalLineItem response = await proposalLineItemServiceClient.UpdateProposalLineItemAsync(proposalLineItem, updateMask);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateProposalLineItems</summary>
        public void BatchUpdateProposalLineItemsRequestObject()
        {
            // Snippet: BatchUpdateProposalLineItems(BatchUpdateProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            BatchUpdateProposalLineItemsRequest request = new BatchUpdateProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Requests =
                {
                    new UpdateProposalLineItemRequest(),
                },
            };
            // Make the request
            BatchUpdateProposalLineItemsResponse response = proposalLineItemServiceClient.BatchUpdateProposalLineItems(request);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateProposalLineItemsAsync</summary>
        public async Task BatchUpdateProposalLineItemsRequestObjectAsync()
        {
            // Snippet: BatchUpdateProposalLineItemsAsync(BatchUpdateProposalLineItemsRequest, CallSettings)
            // Additional: BatchUpdateProposalLineItemsAsync(BatchUpdateProposalLineItemsRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchUpdateProposalLineItemsRequest request = new BatchUpdateProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Requests =
                {
                    new UpdateProposalLineItemRequest(),
                },
            };
            // Make the request
            BatchUpdateProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchUpdateProposalLineItemsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateProposalLineItems</summary>
        public void BatchUpdateProposalLineItems()
        {
            // Snippet: BatchUpdateProposalLineItems(string, IEnumerable<UpdateProposalLineItemRequest>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<UpdateProposalLineItemRequest> requests = new UpdateProposalLineItemRequest[]
            {
                new UpdateProposalLineItemRequest(),
            };
            // Make the request
            BatchUpdateProposalLineItemsResponse response = proposalLineItemServiceClient.BatchUpdateProposalLineItems(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateProposalLineItemsAsync</summary>
        public async Task BatchUpdateProposalLineItemsAsync()
        {
            // Snippet: BatchUpdateProposalLineItemsAsync(string, IEnumerable<UpdateProposalLineItemRequest>, CallSettings)
            // Additional: BatchUpdateProposalLineItemsAsync(string, IEnumerable<UpdateProposalLineItemRequest>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<UpdateProposalLineItemRequest> requests = new UpdateProposalLineItemRequest[]
            {
                new UpdateProposalLineItemRequest(),
            };
            // Make the request
            BatchUpdateProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchUpdateProposalLineItemsAsync(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateProposalLineItems</summary>
        public void BatchUpdateProposalLineItemsResourceNames()
        {
            // Snippet: BatchUpdateProposalLineItems(NetworkName, IEnumerable<UpdateProposalLineItemRequest>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<UpdateProposalLineItemRequest> requests = new UpdateProposalLineItemRequest[]
            {
                new UpdateProposalLineItemRequest(),
            };
            // Make the request
            BatchUpdateProposalLineItemsResponse response = proposalLineItemServiceClient.BatchUpdateProposalLineItems(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateProposalLineItemsAsync</summary>
        public async Task BatchUpdateProposalLineItemsResourceNamesAsync()
        {
            // Snippet: BatchUpdateProposalLineItemsAsync(NetworkName, IEnumerable<UpdateProposalLineItemRequest>, CallSettings)
            // Additional: BatchUpdateProposalLineItemsAsync(NetworkName, IEnumerable<UpdateProposalLineItemRequest>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<UpdateProposalLineItemRequest> requests = new UpdateProposalLineItemRequest[]
            {
                new UpdateProposalLineItemRequest(),
            };
            // Make the request
            BatchUpdateProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchUpdateProposalLineItemsAsync(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveProposalLineItems</summary>
        public void BatchArchiveProposalLineItemsRequestObject()
        {
            // Snippet: BatchArchiveProposalLineItems(BatchArchiveProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            BatchArchiveProposalLineItemsRequest request = new BatchArchiveProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
            };
            // Make the request
            BatchArchiveProposalLineItemsResponse response = proposalLineItemServiceClient.BatchArchiveProposalLineItems(request);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveProposalLineItemsAsync</summary>
        public async Task BatchArchiveProposalLineItemsRequestObjectAsync()
        {
            // Snippet: BatchArchiveProposalLineItemsAsync(BatchArchiveProposalLineItemsRequest, CallSettings)
            // Additional: BatchArchiveProposalLineItemsAsync(BatchArchiveProposalLineItemsRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchArchiveProposalLineItemsRequest request = new BatchArchiveProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
            };
            // Make the request
            BatchArchiveProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchArchiveProposalLineItemsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveProposalLineItems</summary>
        public void BatchArchiveProposalLineItems()
        {
            // Snippet: BatchArchiveProposalLineItems(string, IEnumerable<string>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchArchiveProposalLineItemsResponse response = proposalLineItemServiceClient.BatchArchiveProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveProposalLineItemsAsync</summary>
        public async Task BatchArchiveProposalLineItemsAsync()
        {
            // Snippet: BatchArchiveProposalLineItemsAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchArchiveProposalLineItemsAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchArchiveProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchArchiveProposalLineItemsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveProposalLineItems</summary>
        public void BatchArchiveProposalLineItemsResourceNames()
        {
            // Snippet: BatchArchiveProposalLineItems(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchArchiveProposalLineItemsResponse response = proposalLineItemServiceClient.BatchArchiveProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveProposalLineItemsAsync</summary>
        public async Task BatchArchiveProposalLineItemsResourceNamesAsync()
        {
            // Snippet: BatchArchiveProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Additional: BatchArchiveProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchArchiveProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchArchiveProposalLineItemsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveProposalLineItems</summary>
        public void BatchUnarchiveProposalLineItemsRequestObject()
        {
            // Snippet: BatchUnarchiveProposalLineItems(BatchUnarchiveProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            BatchUnarchiveProposalLineItemsRequest request = new BatchUnarchiveProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
            };
            // Make the request
            BatchUnarchiveProposalLineItemsResponse response = proposalLineItemServiceClient.BatchUnarchiveProposalLineItems(request);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveProposalLineItemsAsync</summary>
        public async Task BatchUnarchiveProposalLineItemsRequestObjectAsync()
        {
            // Snippet: BatchUnarchiveProposalLineItemsAsync(BatchUnarchiveProposalLineItemsRequest, CallSettings)
            // Additional: BatchUnarchiveProposalLineItemsAsync(BatchUnarchiveProposalLineItemsRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchUnarchiveProposalLineItemsRequest request = new BatchUnarchiveProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
            };
            // Make the request
            BatchUnarchiveProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchUnarchiveProposalLineItemsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveProposalLineItems</summary>
        public void BatchUnarchiveProposalLineItems()
        {
            // Snippet: BatchUnarchiveProposalLineItems(string, IEnumerable<string>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchUnarchiveProposalLineItemsResponse response = proposalLineItemServiceClient.BatchUnarchiveProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveProposalLineItemsAsync</summary>
        public async Task BatchUnarchiveProposalLineItemsAsync()
        {
            // Snippet: BatchUnarchiveProposalLineItemsAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchUnarchiveProposalLineItemsAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchUnarchiveProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchUnarchiveProposalLineItemsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveProposalLineItems</summary>
        public void BatchUnarchiveProposalLineItemsResourceNames()
        {
            // Snippet: BatchUnarchiveProposalLineItems(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchUnarchiveProposalLineItemsResponse response = proposalLineItemServiceClient.BatchUnarchiveProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveProposalLineItemsAsync</summary>
        public async Task BatchUnarchiveProposalLineItemsResourceNamesAsync()
        {
            // Snippet: BatchUnarchiveProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Additional: BatchUnarchiveProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchUnarchiveProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchUnarchiveProposalLineItemsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchReleaseProposalLineItems</summary>
        public void BatchReleaseProposalLineItemsRequestObject()
        {
            // Snippet: BatchReleaseProposalLineItems(BatchReleaseProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            BatchReleaseProposalLineItemsRequest request = new BatchReleaseProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
            };
            // Make the request
            BatchReleaseProposalLineItemsResponse response = proposalLineItemServiceClient.BatchReleaseProposalLineItems(request);
            // End snippet
        }

        /// <summary>Snippet for BatchReleaseProposalLineItemsAsync</summary>
        public async Task BatchReleaseProposalLineItemsRequestObjectAsync()
        {
            // Snippet: BatchReleaseProposalLineItemsAsync(BatchReleaseProposalLineItemsRequest, CallSettings)
            // Additional: BatchReleaseProposalLineItemsAsync(BatchReleaseProposalLineItemsRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchReleaseProposalLineItemsRequest request = new BatchReleaseProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
            };
            // Make the request
            BatchReleaseProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchReleaseProposalLineItemsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchReleaseProposalLineItems</summary>
        public void BatchReleaseProposalLineItems()
        {
            // Snippet: BatchReleaseProposalLineItems(string, IEnumerable<string>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchReleaseProposalLineItemsResponse response = proposalLineItemServiceClient.BatchReleaseProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchReleaseProposalLineItemsAsync</summary>
        public async Task BatchReleaseProposalLineItemsAsync()
        {
            // Snippet: BatchReleaseProposalLineItemsAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchReleaseProposalLineItemsAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchReleaseProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchReleaseProposalLineItemsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchReleaseProposalLineItems</summary>
        public void BatchReleaseProposalLineItemsResourceNames()
        {
            // Snippet: BatchReleaseProposalLineItems(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchReleaseProposalLineItemsResponse response = proposalLineItemServiceClient.BatchReleaseProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchReleaseProposalLineItemsAsync</summary>
        public async Task BatchReleaseProposalLineItemsResourceNamesAsync()
        {
            // Snippet: BatchReleaseProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Additional: BatchReleaseProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchReleaseProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchReleaseProposalLineItemsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchPauseProposalLineItems</summary>
        public void BatchPauseProposalLineItemsRequestObject()
        {
            // Snippet: BatchPauseProposalLineItems(BatchPauseProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            BatchPauseProposalLineItemsRequest request = new BatchPauseProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
                Reason = "",
            };
            // Make the request
            BatchPauseProposalLineItemsResponse response = proposalLineItemServiceClient.BatchPauseProposalLineItems(request);
            // End snippet
        }

        /// <summary>Snippet for BatchPauseProposalLineItemsAsync</summary>
        public async Task BatchPauseProposalLineItemsRequestObjectAsync()
        {
            // Snippet: BatchPauseProposalLineItemsAsync(BatchPauseProposalLineItemsRequest, CallSettings)
            // Additional: BatchPauseProposalLineItemsAsync(BatchPauseProposalLineItemsRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchPauseProposalLineItemsRequest request = new BatchPauseProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
                Reason = "",
            };
            // Make the request
            BatchPauseProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchPauseProposalLineItemsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchPauseProposalLineItems</summary>
        public void BatchPauseProposalLineItems()
        {
            // Snippet: BatchPauseProposalLineItems(string, IEnumerable<string>, string, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            string reason = "";
            // Make the request
            BatchPauseProposalLineItemsResponse response = proposalLineItemServiceClient.BatchPauseProposalLineItems(parent, names, reason);
            // End snippet
        }

        /// <summary>Snippet for BatchPauseProposalLineItemsAsync</summary>
        public async Task BatchPauseProposalLineItemsAsync()
        {
            // Snippet: BatchPauseProposalLineItemsAsync(string, IEnumerable<string>, string, CallSettings)
            // Additional: BatchPauseProposalLineItemsAsync(string, IEnumerable<string>, string, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            string reason = "";
            // Make the request
            BatchPauseProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchPauseProposalLineItemsAsync(parent, names, reason);
            // End snippet
        }

        /// <summary>Snippet for BatchPauseProposalLineItems</summary>
        public void BatchPauseProposalLineItemsResourceNames()
        {
            // Snippet: BatchPauseProposalLineItems(NetworkName, IEnumerable<ProposalLineItemName>, string, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            string reason = "";
            // Make the request
            BatchPauseProposalLineItemsResponse response = proposalLineItemServiceClient.BatchPauseProposalLineItems(parent, names, reason);
            // End snippet
        }

        /// <summary>Snippet for BatchPauseProposalLineItemsAsync</summary>
        public async Task BatchPauseProposalLineItemsResourceNamesAsync()
        {
            // Snippet: BatchPauseProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, string, CallSettings)
            // Additional: BatchPauseProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, string, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            string reason = "";
            // Make the request
            BatchPauseProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchPauseProposalLineItemsAsync(parent, names, reason);
            // End snippet
        }

        /// <summary>Snippet for BatchResumeProposalLineItems</summary>
        public void BatchResumeProposalLineItemsRequestObject()
        {
            // Snippet: BatchResumeProposalLineItems(BatchResumeProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            BatchResumeProposalLineItemsRequest request = new BatchResumeProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
            };
            // Make the request
            BatchResumeProposalLineItemsResponse response = proposalLineItemServiceClient.BatchResumeProposalLineItems(request);
            // End snippet
        }

        /// <summary>Snippet for BatchResumeProposalLineItemsAsync</summary>
        public async Task BatchResumeProposalLineItemsRequestObjectAsync()
        {
            // Snippet: BatchResumeProposalLineItemsAsync(BatchResumeProposalLineItemsRequest, CallSettings)
            // Additional: BatchResumeProposalLineItemsAsync(BatchResumeProposalLineItemsRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchResumeProposalLineItemsRequest request = new BatchResumeProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
            };
            // Make the request
            BatchResumeProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchResumeProposalLineItemsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchResumeProposalLineItems</summary>
        public void BatchResumeProposalLineItems()
        {
            // Snippet: BatchResumeProposalLineItems(string, IEnumerable<string>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchResumeProposalLineItemsResponse response = proposalLineItemServiceClient.BatchResumeProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchResumeProposalLineItemsAsync</summary>
        public async Task BatchResumeProposalLineItemsAsync()
        {
            // Snippet: BatchResumeProposalLineItemsAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchResumeProposalLineItemsAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchResumeProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchResumeProposalLineItemsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchResumeProposalLineItems</summary>
        public void BatchResumeProposalLineItemsResourceNames()
        {
            // Snippet: BatchResumeProposalLineItems(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchResumeProposalLineItemsResponse response = proposalLineItemServiceClient.BatchResumeProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchResumeProposalLineItemsAsync</summary>
        public async Task BatchResumeProposalLineItemsResourceNamesAsync()
        {
            // Snippet: BatchResumeProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Additional: BatchResumeProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchResumeProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchResumeProposalLineItemsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchReserveProposalLineItems</summary>
        public void BatchReserveProposalLineItemsRequestObject()
        {
            // Snippet: BatchReserveProposalLineItems(BatchReserveProposalLineItemsRequest, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            BatchReserveProposalLineItemsRequest request = new BatchReserveProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
                AllowOverbook = false,
            };
            // Make the request
            BatchReserveProposalLineItemsResponse response = proposalLineItemServiceClient.BatchReserveProposalLineItems(request);
            // End snippet
        }

        /// <summary>Snippet for BatchReserveProposalLineItemsAsync</summary>
        public async Task BatchReserveProposalLineItemsRequestObjectAsync()
        {
            // Snippet: BatchReserveProposalLineItemsAsync(BatchReserveProposalLineItemsRequest, CallSettings)
            // Additional: BatchReserveProposalLineItemsAsync(BatchReserveProposalLineItemsRequest, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchReserveProposalLineItemsRequest request = new BatchReserveProposalLineItemsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                ProposalLineItemNames =
                {
                    ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
                },
                AllowOverbook = false,
            };
            // Make the request
            BatchReserveProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchReserveProposalLineItemsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchReserveProposalLineItems</summary>
        public void BatchReserveProposalLineItems()
        {
            // Snippet: BatchReserveProposalLineItems(string, IEnumerable<string>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchReserveProposalLineItemsResponse response = proposalLineItemServiceClient.BatchReserveProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchReserveProposalLineItemsAsync</summary>
        public async Task BatchReserveProposalLineItemsAsync()
        {
            // Snippet: BatchReserveProposalLineItemsAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchReserveProposalLineItemsAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/proposalLineItems/[PROPOSAL_LINE_ITEM]",
            };
            // Make the request
            BatchReserveProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchReserveProposalLineItemsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchReserveProposalLineItems</summary>
        public void BatchReserveProposalLineItemsResourceNames()
        {
            // Snippet: BatchReserveProposalLineItems(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = ProposalLineItemServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchReserveProposalLineItemsResponse response = proposalLineItemServiceClient.BatchReserveProposalLineItems(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchReserveProposalLineItemsAsync</summary>
        public async Task BatchReserveProposalLineItemsResourceNamesAsync()
        {
            // Snippet: BatchReserveProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CallSettings)
            // Additional: BatchReserveProposalLineItemsAsync(NetworkName, IEnumerable<ProposalLineItemName>, CancellationToken)
            // Create client
            ProposalLineItemServiceClient proposalLineItemServiceClient = await ProposalLineItemServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<ProposalLineItemName> names = new ProposalLineItemName[]
            {
                ProposalLineItemName.FromNetworkCodeProposalLineItem("[NETWORK_CODE]", "[PROPOSAL_LINE_ITEM]"),
            };
            // Make the request
            BatchReserveProposalLineItemsResponse response = await proposalLineItemServiceClient.BatchReserveProposalLineItemsAsync(parent, names);
            // End snippet
        }
    }
}
