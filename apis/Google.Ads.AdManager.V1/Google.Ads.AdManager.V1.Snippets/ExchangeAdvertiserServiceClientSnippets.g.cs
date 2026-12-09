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
    public sealed class AllGeneratedExchangeAdvertiserServiceClientSnippets
    {
        /// <summary>Snippet for GetExchangeAdvertiser</summary>
        public void GetExchangeAdvertiserRequestObject()
        {
            // Snippet: GetExchangeAdvertiser(GetExchangeAdvertiserRequest, CallSettings)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = ExchangeAdvertiserServiceClient.Create();
            // Initialize request argument(s)
            GetExchangeAdvertiserRequest request = new GetExchangeAdvertiserRequest
            {
                ExchangeAdvertiserName = ExchangeAdvertiserName.FromNetworkCodeExchangeAdvertiser("[NETWORK_CODE]", "[EXCHANGE_ADVERTISER]"),
            };
            // Make the request
            ExchangeAdvertiser response = exchangeAdvertiserServiceClient.GetExchangeAdvertiser(request);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeAdvertiserAsync</summary>
        public async Task GetExchangeAdvertiserRequestObjectAsync()
        {
            // Snippet: GetExchangeAdvertiserAsync(GetExchangeAdvertiserRequest, CallSettings)
            // Additional: GetExchangeAdvertiserAsync(GetExchangeAdvertiserRequest, CancellationToken)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = await ExchangeAdvertiserServiceClient.CreateAsync();
            // Initialize request argument(s)
            GetExchangeAdvertiserRequest request = new GetExchangeAdvertiserRequest
            {
                ExchangeAdvertiserName = ExchangeAdvertiserName.FromNetworkCodeExchangeAdvertiser("[NETWORK_CODE]", "[EXCHANGE_ADVERTISER]"),
            };
            // Make the request
            ExchangeAdvertiser response = await exchangeAdvertiserServiceClient.GetExchangeAdvertiserAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeAdvertiser</summary>
        public void GetExchangeAdvertiser()
        {
            // Snippet: GetExchangeAdvertiser(string, CallSettings)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = ExchangeAdvertiserServiceClient.Create();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/exchangeAdvertisers/[EXCHANGE_ADVERTISER]";
            // Make the request
            ExchangeAdvertiser response = exchangeAdvertiserServiceClient.GetExchangeAdvertiser(name);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeAdvertiserAsync</summary>
        public async Task GetExchangeAdvertiserAsync()
        {
            // Snippet: GetExchangeAdvertiserAsync(string, CallSettings)
            // Additional: GetExchangeAdvertiserAsync(string, CancellationToken)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = await ExchangeAdvertiserServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/exchangeAdvertisers/[EXCHANGE_ADVERTISER]";
            // Make the request
            ExchangeAdvertiser response = await exchangeAdvertiserServiceClient.GetExchangeAdvertiserAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeAdvertiser</summary>
        public void GetExchangeAdvertiserResourceNames()
        {
            // Snippet: GetExchangeAdvertiser(ExchangeAdvertiserName, CallSettings)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = ExchangeAdvertiserServiceClient.Create();
            // Initialize request argument(s)
            ExchangeAdvertiserName name = ExchangeAdvertiserName.FromNetworkCodeExchangeAdvertiser("[NETWORK_CODE]", "[EXCHANGE_ADVERTISER]");
            // Make the request
            ExchangeAdvertiser response = exchangeAdvertiserServiceClient.GetExchangeAdvertiser(name);
            // End snippet
        }

        /// <summary>Snippet for GetExchangeAdvertiserAsync</summary>
        public async Task GetExchangeAdvertiserResourceNamesAsync()
        {
            // Snippet: GetExchangeAdvertiserAsync(ExchangeAdvertiserName, CallSettings)
            // Additional: GetExchangeAdvertiserAsync(ExchangeAdvertiserName, CancellationToken)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = await ExchangeAdvertiserServiceClient.CreateAsync();
            // Initialize request argument(s)
            ExchangeAdvertiserName name = ExchangeAdvertiserName.FromNetworkCodeExchangeAdvertiser("[NETWORK_CODE]", "[EXCHANGE_ADVERTISER]");
            // Make the request
            ExchangeAdvertiser response = await exchangeAdvertiserServiceClient.GetExchangeAdvertiserAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListExchangeAdvertisers</summary>
        public void ListExchangeAdvertisersRequestObject()
        {
            // Snippet: ListExchangeAdvertisers(ListExchangeAdvertisersRequest, CallSettings)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = ExchangeAdvertiserServiceClient.Create();
            // Initialize request argument(s)
            ListExchangeAdvertisersRequest request = new ListExchangeAdvertisersRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> response = exchangeAdvertiserServiceClient.ListExchangeAdvertisers(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExchangeAdvertiser item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListExchangeAdvertisersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeAdvertiser item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeAdvertiser> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeAdvertiser item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeAdvertisersAsync</summary>
        public async Task ListExchangeAdvertisersRequestObjectAsync()
        {
            // Snippet: ListExchangeAdvertisersAsync(ListExchangeAdvertisersRequest, CallSettings)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = await ExchangeAdvertiserServiceClient.CreateAsync();
            // Initialize request argument(s)
            ListExchangeAdvertisersRequest request = new ListExchangeAdvertisersRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedAsyncEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> response = exchangeAdvertiserServiceClient.ListExchangeAdvertisersAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExchangeAdvertiser item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListExchangeAdvertisersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeAdvertiser item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeAdvertiser> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeAdvertiser item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeAdvertisers</summary>
        public void ListExchangeAdvertisers()
        {
            // Snippet: ListExchangeAdvertisers(string, string, int?, CallSettings)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = ExchangeAdvertiserServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> response = exchangeAdvertiserServiceClient.ListExchangeAdvertisers(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExchangeAdvertiser item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListExchangeAdvertisersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeAdvertiser item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeAdvertiser> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeAdvertiser item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeAdvertisersAsync</summary>
        public async Task ListExchangeAdvertisersAsync()
        {
            // Snippet: ListExchangeAdvertisersAsync(string, string, int?, CallSettings)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = await ExchangeAdvertiserServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedAsyncEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> response = exchangeAdvertiserServiceClient.ListExchangeAdvertisersAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExchangeAdvertiser item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListExchangeAdvertisersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeAdvertiser item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeAdvertiser> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeAdvertiser item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeAdvertisers</summary>
        public void ListExchangeAdvertisersResourceNames()
        {
            // Snippet: ListExchangeAdvertisers(NetworkName, string, int?, CallSettings)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = ExchangeAdvertiserServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> response = exchangeAdvertiserServiceClient.ListExchangeAdvertisers(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExchangeAdvertiser item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListExchangeAdvertisersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeAdvertiser item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeAdvertiser> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeAdvertiser item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListExchangeAdvertisersAsync</summary>
        public async Task ListExchangeAdvertisersResourceNamesAsync()
        {
            // Snippet: ListExchangeAdvertisersAsync(NetworkName, string, int?, CallSettings)
            // Create client
            ExchangeAdvertiserServiceClient exchangeAdvertiserServiceClient = await ExchangeAdvertiserServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedAsyncEnumerable<ListExchangeAdvertisersResponse, ExchangeAdvertiser> response = exchangeAdvertiserServiceClient.ListExchangeAdvertisersAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExchangeAdvertiser item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListExchangeAdvertisersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExchangeAdvertiser item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExchangeAdvertiser> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExchangeAdvertiser item in singlePage)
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
