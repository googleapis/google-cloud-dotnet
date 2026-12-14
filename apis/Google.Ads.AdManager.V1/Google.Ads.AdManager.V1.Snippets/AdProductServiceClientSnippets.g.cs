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
    public sealed class AllGeneratedAdProductServiceClientSnippets
    {
        /// <summary>Snippet for GetAdProduct</summary>
        public void GetAdProductRequestObject()
        {
            // Snippet: GetAdProduct(GetAdProductRequest, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            GetAdProductRequest request = new GetAdProductRequest
            {
                AdProductName = AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
            };
            // Make the request
            AdProduct response = adProductServiceClient.GetAdProduct(request);
            // End snippet
        }

        /// <summary>Snippet for GetAdProductAsync</summary>
        public async Task GetAdProductRequestObjectAsync()
        {
            // Snippet: GetAdProductAsync(GetAdProductRequest, CallSettings)
            // Additional: GetAdProductAsync(GetAdProductRequest, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            GetAdProductRequest request = new GetAdProductRequest
            {
                AdProductName = AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
            };
            // Make the request
            AdProduct response = await adProductServiceClient.GetAdProductAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetAdProduct</summary>
        public void GetAdProduct()
        {
            // Snippet: GetAdProduct(string, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/adProducts/[AD_PRODUCT]";
            // Make the request
            AdProduct response = adProductServiceClient.GetAdProduct(name);
            // End snippet
        }

        /// <summary>Snippet for GetAdProductAsync</summary>
        public async Task GetAdProductAsync()
        {
            // Snippet: GetAdProductAsync(string, CallSettings)
            // Additional: GetAdProductAsync(string, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/adProducts/[AD_PRODUCT]";
            // Make the request
            AdProduct response = await adProductServiceClient.GetAdProductAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetAdProduct</summary>
        public void GetAdProductResourceNames()
        {
            // Snippet: GetAdProduct(AdProductName, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            AdProductName name = AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]");
            // Make the request
            AdProduct response = adProductServiceClient.GetAdProduct(name);
            // End snippet
        }

        /// <summary>Snippet for GetAdProductAsync</summary>
        public async Task GetAdProductResourceNamesAsync()
        {
            // Snippet: GetAdProductAsync(AdProductName, CallSettings)
            // Additional: GetAdProductAsync(AdProductName, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            AdProductName name = AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]");
            // Make the request
            AdProduct response = await adProductServiceClient.GetAdProductAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListAdProducts</summary>
        public void ListAdProductsRequestObject()
        {
            // Snippet: ListAdProducts(ListAdProductsRequest, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            ListAdProductsRequest request = new ListAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedEnumerable<ListAdProductsResponse, AdProduct> response = adProductServiceClient.ListAdProducts(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (AdProduct item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAdProductsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdProduct item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdProduct> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdProduct item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdProductsAsync</summary>
        public async Task ListAdProductsRequestObjectAsync()
        {
            // Snippet: ListAdProductsAsync(ListAdProductsRequest, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            ListAdProductsRequest request = new ListAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedAsyncEnumerable<ListAdProductsResponse, AdProduct> response = adProductServiceClient.ListAdProductsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (AdProduct item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAdProductsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdProduct item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdProduct> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdProduct item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdProducts</summary>
        public void ListAdProducts()
        {
            // Snippet: ListAdProducts(string, string, int?, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedEnumerable<ListAdProductsResponse, AdProduct> response = adProductServiceClient.ListAdProducts(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (AdProduct item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAdProductsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdProduct item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdProduct> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdProduct item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdProductsAsync</summary>
        public async Task ListAdProductsAsync()
        {
            // Snippet: ListAdProductsAsync(string, string, int?, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedAsyncEnumerable<ListAdProductsResponse, AdProduct> response = adProductServiceClient.ListAdProductsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (AdProduct item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAdProductsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdProduct item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdProduct> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdProduct item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdProducts</summary>
        public void ListAdProductsResourceNames()
        {
            // Snippet: ListAdProducts(NetworkName, string, int?, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedEnumerable<ListAdProductsResponse, AdProduct> response = adProductServiceClient.ListAdProducts(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (AdProduct item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAdProductsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdProduct item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdProduct> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdProduct item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdProductsAsync</summary>
        public async Task ListAdProductsResourceNamesAsync()
        {
            // Snippet: ListAdProductsAsync(NetworkName, string, int?, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedAsyncEnumerable<ListAdProductsResponse, AdProduct> response = adProductServiceClient.ListAdProductsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (AdProduct item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAdProductsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdProduct item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdProduct> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdProduct item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for CreateAdProduct</summary>
        public void CreateAdProductRequestObject()
        {
            // Snippet: CreateAdProduct(CreateAdProductRequest, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            CreateAdProductRequest request = new CreateAdProductRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                AdProduct = new AdProduct(),
            };
            // Make the request
            AdProduct response = adProductServiceClient.CreateAdProduct(request);
            // End snippet
        }

        /// <summary>Snippet for CreateAdProductAsync</summary>
        public async Task CreateAdProductRequestObjectAsync()
        {
            // Snippet: CreateAdProductAsync(CreateAdProductRequest, CallSettings)
            // Additional: CreateAdProductAsync(CreateAdProductRequest, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            CreateAdProductRequest request = new CreateAdProductRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                AdProduct = new AdProduct(),
            };
            // Make the request
            AdProduct response = await adProductServiceClient.CreateAdProductAsync(request);
            // End snippet
        }

        /// <summary>Snippet for CreateAdProduct</summary>
        public void CreateAdProduct()
        {
            // Snippet: CreateAdProduct(string, AdProduct, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            AdProduct adProduct = new AdProduct();
            // Make the request
            AdProduct response = adProductServiceClient.CreateAdProduct(parent, adProduct);
            // End snippet
        }

        /// <summary>Snippet for CreateAdProductAsync</summary>
        public async Task CreateAdProductAsync()
        {
            // Snippet: CreateAdProductAsync(string, AdProduct, CallSettings)
            // Additional: CreateAdProductAsync(string, AdProduct, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            AdProduct adProduct = new AdProduct();
            // Make the request
            AdProduct response = await adProductServiceClient.CreateAdProductAsync(parent, adProduct);
            // End snippet
        }

        /// <summary>Snippet for CreateAdProduct</summary>
        public void CreateAdProductResourceNames()
        {
            // Snippet: CreateAdProduct(NetworkName, AdProduct, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            AdProduct adProduct = new AdProduct();
            // Make the request
            AdProduct response = adProductServiceClient.CreateAdProduct(parent, adProduct);
            // End snippet
        }

        /// <summary>Snippet for CreateAdProductAsync</summary>
        public async Task CreateAdProductResourceNamesAsync()
        {
            // Snippet: CreateAdProductAsync(NetworkName, AdProduct, CallSettings)
            // Additional: CreateAdProductAsync(NetworkName, AdProduct, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            AdProduct adProduct = new AdProduct();
            // Make the request
            AdProduct response = await adProductServiceClient.CreateAdProductAsync(parent, adProduct);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateAdProducts</summary>
        public void BatchCreateAdProductsRequestObject()
        {
            // Snippet: BatchCreateAdProducts(BatchCreateAdProductsRequest, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            BatchCreateAdProductsRequest request = new BatchCreateAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Requests =
                {
                    new CreateAdProductRequest(),
                },
            };
            // Make the request
            BatchCreateAdProductsResponse response = adProductServiceClient.BatchCreateAdProducts(request);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateAdProductsAsync</summary>
        public async Task BatchCreateAdProductsRequestObjectAsync()
        {
            // Snippet: BatchCreateAdProductsAsync(BatchCreateAdProductsRequest, CallSettings)
            // Additional: BatchCreateAdProductsAsync(BatchCreateAdProductsRequest, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchCreateAdProductsRequest request = new BatchCreateAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Requests =
                {
                    new CreateAdProductRequest(),
                },
            };
            // Make the request
            BatchCreateAdProductsResponse response = await adProductServiceClient.BatchCreateAdProductsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateAdProducts</summary>
        public void BatchCreateAdProducts()
        {
            // Snippet: BatchCreateAdProducts(string, IEnumerable<CreateAdProductRequest>, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<CreateAdProductRequest> requests = new CreateAdProductRequest[]
            {
                new CreateAdProductRequest(),
            };
            // Make the request
            BatchCreateAdProductsResponse response = adProductServiceClient.BatchCreateAdProducts(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateAdProductsAsync</summary>
        public async Task BatchCreateAdProductsAsync()
        {
            // Snippet: BatchCreateAdProductsAsync(string, IEnumerable<CreateAdProductRequest>, CallSettings)
            // Additional: BatchCreateAdProductsAsync(string, IEnumerable<CreateAdProductRequest>, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<CreateAdProductRequest> requests = new CreateAdProductRequest[]
            {
                new CreateAdProductRequest(),
            };
            // Make the request
            BatchCreateAdProductsResponse response = await adProductServiceClient.BatchCreateAdProductsAsync(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateAdProducts</summary>
        public void BatchCreateAdProductsResourceNames()
        {
            // Snippet: BatchCreateAdProducts(NetworkName, IEnumerable<CreateAdProductRequest>, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<CreateAdProductRequest> requests = new CreateAdProductRequest[]
            {
                new CreateAdProductRequest(),
            };
            // Make the request
            BatchCreateAdProductsResponse response = adProductServiceClient.BatchCreateAdProducts(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateAdProductsAsync</summary>
        public async Task BatchCreateAdProductsResourceNamesAsync()
        {
            // Snippet: BatchCreateAdProductsAsync(NetworkName, IEnumerable<CreateAdProductRequest>, CallSettings)
            // Additional: BatchCreateAdProductsAsync(NetworkName, IEnumerable<CreateAdProductRequest>, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<CreateAdProductRequest> requests = new CreateAdProductRequest[]
            {
                new CreateAdProductRequest(),
            };
            // Make the request
            BatchCreateAdProductsResponse response = await adProductServiceClient.BatchCreateAdProductsAsync(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for UpdateAdProduct</summary>
        public void UpdateAdProductRequestObject()
        {
            // Snippet: UpdateAdProduct(UpdateAdProductRequest, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            UpdateAdProductRequest request = new UpdateAdProductRequest
            {
                AdProduct = new AdProduct(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            AdProduct response = adProductServiceClient.UpdateAdProduct(request);
            // End snippet
        }

        /// <summary>Snippet for UpdateAdProductAsync</summary>
        public async Task UpdateAdProductRequestObjectAsync()
        {
            // Snippet: UpdateAdProductAsync(UpdateAdProductRequest, CallSettings)
            // Additional: UpdateAdProductAsync(UpdateAdProductRequest, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            UpdateAdProductRequest request = new UpdateAdProductRequest
            {
                AdProduct = new AdProduct(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            AdProduct response = await adProductServiceClient.UpdateAdProductAsync(request);
            // End snippet
        }

        /// <summary>Snippet for UpdateAdProduct</summary>
        public void UpdateAdProduct()
        {
            // Snippet: UpdateAdProduct(AdProduct, FieldMask, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            AdProduct adProduct = new AdProduct();
            FieldMask updateMask = new FieldMask();
            // Make the request
            AdProduct response = adProductServiceClient.UpdateAdProduct(adProduct, updateMask);
            // End snippet
        }

        /// <summary>Snippet for UpdateAdProductAsync</summary>
        public async Task UpdateAdProductAsync()
        {
            // Snippet: UpdateAdProductAsync(AdProduct, FieldMask, CallSettings)
            // Additional: UpdateAdProductAsync(AdProduct, FieldMask, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            AdProduct adProduct = new AdProduct();
            FieldMask updateMask = new FieldMask();
            // Make the request
            AdProduct response = await adProductServiceClient.UpdateAdProductAsync(adProduct, updateMask);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateAdProducts</summary>
        public void BatchUpdateAdProductsRequestObject()
        {
            // Snippet: BatchUpdateAdProducts(BatchUpdateAdProductsRequest, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            BatchUpdateAdProductsRequest request = new BatchUpdateAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Requests =
                {
                    new UpdateAdProductRequest(),
                },
            };
            // Make the request
            BatchUpdateAdProductsResponse response = adProductServiceClient.BatchUpdateAdProducts(request);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateAdProductsAsync</summary>
        public async Task BatchUpdateAdProductsRequestObjectAsync()
        {
            // Snippet: BatchUpdateAdProductsAsync(BatchUpdateAdProductsRequest, CallSettings)
            // Additional: BatchUpdateAdProductsAsync(BatchUpdateAdProductsRequest, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchUpdateAdProductsRequest request = new BatchUpdateAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Requests =
                {
                    new UpdateAdProductRequest(),
                },
            };
            // Make the request
            BatchUpdateAdProductsResponse response = await adProductServiceClient.BatchUpdateAdProductsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateAdProducts</summary>
        public void BatchUpdateAdProducts()
        {
            // Snippet: BatchUpdateAdProducts(string, IEnumerable<UpdateAdProductRequest>, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<UpdateAdProductRequest> requests = new UpdateAdProductRequest[]
            {
                new UpdateAdProductRequest(),
            };
            // Make the request
            BatchUpdateAdProductsResponse response = adProductServiceClient.BatchUpdateAdProducts(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateAdProductsAsync</summary>
        public async Task BatchUpdateAdProductsAsync()
        {
            // Snippet: BatchUpdateAdProductsAsync(string, IEnumerable<UpdateAdProductRequest>, CallSettings)
            // Additional: BatchUpdateAdProductsAsync(string, IEnumerable<UpdateAdProductRequest>, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<UpdateAdProductRequest> requests = new UpdateAdProductRequest[]
            {
                new UpdateAdProductRequest(),
            };
            // Make the request
            BatchUpdateAdProductsResponse response = await adProductServiceClient.BatchUpdateAdProductsAsync(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateAdProducts</summary>
        public void BatchUpdateAdProductsResourceNames()
        {
            // Snippet: BatchUpdateAdProducts(NetworkName, IEnumerable<UpdateAdProductRequest>, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<UpdateAdProductRequest> requests = new UpdateAdProductRequest[]
            {
                new UpdateAdProductRequest(),
            };
            // Make the request
            BatchUpdateAdProductsResponse response = adProductServiceClient.BatchUpdateAdProducts(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchUpdateAdProductsAsync</summary>
        public async Task BatchUpdateAdProductsResourceNamesAsync()
        {
            // Snippet: BatchUpdateAdProductsAsync(NetworkName, IEnumerable<UpdateAdProductRequest>, CallSettings)
            // Additional: BatchUpdateAdProductsAsync(NetworkName, IEnumerable<UpdateAdProductRequest>, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<UpdateAdProductRequest> requests = new UpdateAdProductRequest[]
            {
                new UpdateAdProductRequest(),
            };
            // Make the request
            BatchUpdateAdProductsResponse response = await adProductServiceClient.BatchUpdateAdProductsAsync(parent, requests);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveAdProducts</summary>
        public void BatchArchiveAdProductsRequestObject()
        {
            // Snippet: BatchArchiveAdProducts(BatchArchiveAdProductsRequest, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            BatchArchiveAdProductsRequest request = new BatchArchiveAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                AdProductNames =
                {
                    AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
                },
            };
            // Make the request
            BatchArchiveAdProductsResponse response = adProductServiceClient.BatchArchiveAdProducts(request);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveAdProductsAsync</summary>
        public async Task BatchArchiveAdProductsRequestObjectAsync()
        {
            // Snippet: BatchArchiveAdProductsAsync(BatchArchiveAdProductsRequest, CallSettings)
            // Additional: BatchArchiveAdProductsAsync(BatchArchiveAdProductsRequest, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchArchiveAdProductsRequest request = new BatchArchiveAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                AdProductNames =
                {
                    AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
                },
            };
            // Make the request
            BatchArchiveAdProductsResponse response = await adProductServiceClient.BatchArchiveAdProductsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveAdProducts</summary>
        public void BatchArchiveAdProducts()
        {
            // Snippet: BatchArchiveAdProducts(string, IEnumerable<string>, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/adProducts/[AD_PRODUCT]",
            };
            // Make the request
            BatchArchiveAdProductsResponse response = adProductServiceClient.BatchArchiveAdProducts(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveAdProductsAsync</summary>
        public async Task BatchArchiveAdProductsAsync()
        {
            // Snippet: BatchArchiveAdProductsAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchArchiveAdProductsAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/adProducts/[AD_PRODUCT]",
            };
            // Make the request
            BatchArchiveAdProductsResponse response = await adProductServiceClient.BatchArchiveAdProductsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveAdProducts</summary>
        public void BatchArchiveAdProductsResourceNames()
        {
            // Snippet: BatchArchiveAdProducts(NetworkName, IEnumerable<AdProductName>, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<AdProductName> names = new AdProductName[]
            {
                AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
            };
            // Make the request
            BatchArchiveAdProductsResponse response = adProductServiceClient.BatchArchiveAdProducts(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchArchiveAdProductsAsync</summary>
        public async Task BatchArchiveAdProductsResourceNamesAsync()
        {
            // Snippet: BatchArchiveAdProductsAsync(NetworkName, IEnumerable<AdProductName>, CallSettings)
            // Additional: BatchArchiveAdProductsAsync(NetworkName, IEnumerable<AdProductName>, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<AdProductName> names = new AdProductName[]
            {
                AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
            };
            // Make the request
            BatchArchiveAdProductsResponse response = await adProductServiceClient.BatchArchiveAdProductsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveAdProducts</summary>
        public void BatchUnarchiveAdProductsRequestObject()
        {
            // Snippet: BatchUnarchiveAdProducts(BatchUnarchiveAdProductsRequest, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            BatchUnarchiveAdProductsRequest request = new BatchUnarchiveAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                AdProductNames =
                {
                    AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
                },
            };
            // Make the request
            BatchUnarchiveAdProductsResponse response = adProductServiceClient.BatchUnarchiveAdProducts(request);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveAdProductsAsync</summary>
        public async Task BatchUnarchiveAdProductsRequestObjectAsync()
        {
            // Snippet: BatchUnarchiveAdProductsAsync(BatchUnarchiveAdProductsRequest, CallSettings)
            // Additional: BatchUnarchiveAdProductsAsync(BatchUnarchiveAdProductsRequest, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchUnarchiveAdProductsRequest request = new BatchUnarchiveAdProductsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                AdProductNames =
                {
                    AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
                },
            };
            // Make the request
            BatchUnarchiveAdProductsResponse response = await adProductServiceClient.BatchUnarchiveAdProductsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveAdProducts</summary>
        public void BatchUnarchiveAdProducts()
        {
            // Snippet: BatchUnarchiveAdProducts(string, IEnumerable<string>, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/adProducts/[AD_PRODUCT]",
            };
            // Make the request
            BatchUnarchiveAdProductsResponse response = adProductServiceClient.BatchUnarchiveAdProducts(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveAdProductsAsync</summary>
        public async Task BatchUnarchiveAdProductsAsync()
        {
            // Snippet: BatchUnarchiveAdProductsAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchUnarchiveAdProductsAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/adProducts/[AD_PRODUCT]",
            };
            // Make the request
            BatchUnarchiveAdProductsResponse response = await adProductServiceClient.BatchUnarchiveAdProductsAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveAdProducts</summary>
        public void BatchUnarchiveAdProductsResourceNames()
        {
            // Snippet: BatchUnarchiveAdProducts(NetworkName, IEnumerable<AdProductName>, CallSettings)
            // Create client
            AdProductServiceClient adProductServiceClient = AdProductServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<AdProductName> names = new AdProductName[]
            {
                AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
            };
            // Make the request
            BatchUnarchiveAdProductsResponse response = adProductServiceClient.BatchUnarchiveAdProducts(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchUnarchiveAdProductsAsync</summary>
        public async Task BatchUnarchiveAdProductsResourceNamesAsync()
        {
            // Snippet: BatchUnarchiveAdProductsAsync(NetworkName, IEnumerable<AdProductName>, CallSettings)
            // Additional: BatchUnarchiveAdProductsAsync(NetworkName, IEnumerable<AdProductName>, CancellationToken)
            // Create client
            AdProductServiceClient adProductServiceClient = await AdProductServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<AdProductName> names = new AdProductName[]
            {
                AdProductName.FromNetworkCodeAdProduct("[NETWORK_CODE]", "[AD_PRODUCT]"),
            };
            // Make the request
            BatchUnarchiveAdProductsResponse response = await adProductServiceClient.BatchUnarchiveAdProductsAsync(parent, names);
            // End snippet
        }
    }
}
