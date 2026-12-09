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
    using System;
    using System.Threading.Tasks;

    /// <summary>Generated snippets.</summary>
    public sealed class AllGeneratedExchangeBrandServiceClientSnippets
    {
        /// <summary>Snippet for GetExchangeBrand</summary>
        public void GetExchangeBrandRequestObject()
        {
            // Snippet: GetExchangeBrand(GetExchangeBrandRequest, CallSettings)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = ExchangeBrandServiceClient.Create();
            // Initialize request argument(s)
            GetExchangeBrandRequest request = new GetExchangeBrandRequest
            {
                ExchangeBrandName = ExchangeBrandName.FromNetworkCodeExchangeBrand("[NETWORK_CODE]", "[EXCHANGE_BRAND]"),
            };
            // Make the request
            ExchangeBrand response = exchangeBrandServiceClient.GetExchangeBrand(request);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeBrandAsync</summary>
        public async Task GetExchangeBrandRequestObjectAsync()
        {
            // Snippet: GetExchangeBrandAsync(GetExchangeBrandRequest, CallSettings)
            // Additional: GetExchangeBrandAsync(GetExchangeBrandRequest, CancellationToken)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = await ExchangeBrandServiceClient.CreateAsync();
            // Initialize request argument(s)
            GetExchangeBrandRequest request = new GetExchangeBrandRequest
            {
                ExchangeBrandName = ExchangeBrandName.FromNetworkCodeExchangeBrand("[NETWORK_CODE]", "[EXCHANGE_BRAND]"),
            };
            // Make the request
            ExchangeBrand response = await exchangeBrandServiceClient.GetExchangeBrandAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeBrand</summary>
        public void GetExchangeBrand()
        {
            // Snippet: GetExchangeBrand(string, CallSettings)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = ExchangeBrandServiceClient.Create();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/exchangeBrands/[EXCHANGE_BRAND]";
            // Make the request
            ExchangeBrand response = exchangeBrandServiceClient.GetExchangeBrand(name);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeBrandAsync</summary>
        public async Task GetExchangeBrandAsync()
        {
            // Snippet: GetExchangeBrandAsync(string, CallSettings)
            // Additional: GetExchangeBrandAsync(string, CancellationToken)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = await ExchangeBrandServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/exchangeBrands/[EXCHANGE_BRAND]";
            // Make the request
            ExchangeBrand response = await exchangeBrandServiceClient.GetExchangeBrandAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeBrand</summary>
        public void GetExchangeBrandResourceNames()
        {
            // Snippet: GetExchangeBrand(ExchangeBrandName, CallSettings)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = ExchangeBrandServiceClient.Create();
            // Initialize request argument(s)
            ExchangeBrandName name = ExchangeBrandName.FromNetworkCodeExchangeBrand("[NETWORK_CODE]", "[EXCHANGE_BRAND]");
            // Make the request
            ExchangeBrand response = exchangeBrandServiceClient.GetExchangeBrand(name);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeBrandAsync</summary>
        public async Task GetExchangeBrandResourceNamesAsync()
        {
            // Snippet: GetExchangeBrandAsync(ExchangeBrandName, CallSettings)
            // Additional: GetExchangeBrandAsync(ExchangeBrandName, CancellationToken)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = await ExchangeBrandServiceClient.CreateAsync();
            // Initialize request argument(s)
            ExchangeBrandName name = ExchangeBrandName.FromNetworkCodeExchangeBrand("[NETWORK_CODE]", "[EXCHANGE_BRAND]");
            // Make the request
            ExchangeBrand response = await exchangeBrandServiceClient.GetExchangeBrandAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListExchangeBrands</summary>
        public void ListExchangeBrandsRequestObject()
        {
            // Snippet: ListExchangeBrands(ListExchangeBrandsRequest, CallSettings)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = ExchangeBrandServiceClient.Create();
            // Initialize request argument(s)
            ListExchangeBrandsRequest request = new ListExchangeBrandsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedEnumerable<ListExchangeBrandsResponse, ExchangeBrand> response = exchangeBrandServiceClient.ListExchangeBrands(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExchangeBrand item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListExchangeBrandsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeBrand item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeBrand> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeBrand item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeBrandsAsync</summary>
        public async Task ListExchangeBrandsRequestObjectAsync()
        {
            // Snippet: ListExchangeBrandsAsync(ListExchangeBrandsRequest, CallSettings)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = await ExchangeBrandServiceClient.CreateAsync();
            // Initialize request argument(s)
            ListExchangeBrandsRequest request = new ListExchangeBrandsRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedAsyncEnumerable<ListExchangeBrandsResponse, ExchangeBrand> response = exchangeBrandServiceClient.ListExchangeBrandsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExchangeBrand item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListExchangeBrandsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeBrand item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeBrand> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeBrand item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeBrands</summary>
        public void ListExchangeBrands()
        {
            // Snippet: ListExchangeBrands(string, string, int?, CallSettings)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = ExchangeBrandServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedEnumerable<ListExchangeBrandsResponse, ExchangeBrand> response = exchangeBrandServiceClient.ListExchangeBrands(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExchangeBrand item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListExchangeBrandsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeBrand item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeBrand> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeBrand item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeBrandsAsync</summary>
        public async Task ListExchangeBrandsAsync()
        {
            // Snippet: ListExchangeBrandsAsync(string, string, int?, CallSettings)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = await ExchangeBrandServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedAsyncEnumerable<ListExchangeBrandsResponse, ExchangeBrand> response = exchangeBrandServiceClient.ListExchangeBrandsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExchangeBrand item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListExchangeBrandsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeBrand item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeBrand> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeBrand item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeBrands</summary>
        public void ListExchangeBrandsResourceNames()
        {
            // Snippet: ListExchangeBrands(NetworkName, string, int?, CallSettings)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = ExchangeBrandServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedEnumerable<ListExchangeBrandsResponse, ExchangeBrand> response = exchangeBrandServiceClient.ListExchangeBrands(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExchangeBrand item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListExchangeBrandsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeBrand item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeBrand> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeBrand item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeBrandsAsync</summary>
        public async Task ListExchangeBrandsResourceNamesAsync()
        {
            // Snippet: ListExchangeBrandsAsync(NetworkName, string, int?, CallSettings)
            // Create client
            ExchangeBrandServiceClient exchangeBrandServiceClient = await ExchangeBrandServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedAsyncEnumerable<ListExchangeBrandsResponse, ExchangeBrand> response = exchangeBrandServiceClient.ListExchangeBrandsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExchangeBrand item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListExchangeBrandsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeBrand item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeBrand> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeBrand item in singlePage)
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
