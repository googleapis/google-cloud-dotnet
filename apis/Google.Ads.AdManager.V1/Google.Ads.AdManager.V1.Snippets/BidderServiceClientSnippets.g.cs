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
    public sealed class AllGeneratedBidderServiceClientSnippets
    {
        /// <summary>Snippet for GetBidder</summary>
        public void GetBidderRequestObject()
        {
            // Snippet: GetBidder(GetBidderRequest, CallSettings)
            // Create client
            BidderServiceClient bidderServiceClient = BidderServiceClient.Create();
            // Initialize request argument(s)
            GetBidderRequest request = new GetBidderRequest
            {
                BidderName = BidderName.FromNetworkCodeBidder("[NETWORK_CODE]", "[BIDDER]"),
            };
            // Make the request
            Bidder response = bidderServiceClient.GetBidder(request);
            // End snippet
        }

        /// <summary>Snippet for GetBidderAsync</summary>
        public async Task GetBidderRequestObjectAsync()
        {
            // Snippet: GetBidderAsync(GetBidderRequest, CallSettings)
            // Additional: GetBidderAsync(GetBidderRequest, CancellationToken)
            // Create client
            BidderServiceClient bidderServiceClient = await BidderServiceClient.CreateAsync();
            // Initialize request argument(s)
            GetBidderRequest request = new GetBidderRequest
            {
                BidderName = BidderName.FromNetworkCodeBidder("[NETWORK_CODE]", "[BIDDER]"),
            };
            // Make the request
            Bidder response = await bidderServiceClient.GetBidderAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetBidder</summary>
        public void GetBidder()
        {
            // Snippet: GetBidder(string, CallSettings)
            // Create client
            BidderServiceClient bidderServiceClient = BidderServiceClient.Create();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/bidders/[BIDDER]";
            // Make the request
            Bidder response = bidderServiceClient.GetBidder(name);
            // End snippet
        }

        /// <summary>Snippet for GetBidderAsync</summary>
        public async Task GetBidderAsync()
        {
            // Snippet: GetBidderAsync(string, CallSettings)
            // Additional: GetBidderAsync(string, CancellationToken)
            // Create client
            BidderServiceClient bidderServiceClient = await BidderServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/bidders/[BIDDER]";
            // Make the request
            Bidder response = await bidderServiceClient.GetBidderAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetBidder</summary>
        public void GetBidderResourceNames()
        {
            // Snippet: GetBidder(BidderName, CallSettings)
            // Create client
            BidderServiceClient bidderServiceClient = BidderServiceClient.Create();
            // Initialize request argument(s)
            BidderName name = BidderName.FromNetworkCodeBidder("[NETWORK_CODE]", "[BIDDER]");
            // Make the request
            Bidder response = bidderServiceClient.GetBidder(name);
            // End snippet
        }

        /// <summary>Snippet for GetBidderAsync</summary>
        public async Task GetBidderResourceNamesAsync()
        {
            // Snippet: GetBidderAsync(BidderName, CallSettings)
            // Additional: GetBidderAsync(BidderName, CancellationToken)
            // Create client
            BidderServiceClient bidderServiceClient = await BidderServiceClient.CreateAsync();
            // Initialize request argument(s)
            BidderName name = BidderName.FromNetworkCodeBidder("[NETWORK_CODE]", "[BIDDER]");
            // Make the request
            Bidder response = await bidderServiceClient.GetBidderAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListBidders</summary>
        public void ListBiddersRequestObject()
        {
            // Snippet: ListBidders(ListBiddersRequest, CallSettings)
            // Create client
            BidderServiceClient bidderServiceClient = BidderServiceClient.Create();
            // Initialize request argument(s)
            ListBiddersRequest request = new ListBiddersRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedEnumerable<ListBiddersResponse, Bidder> response = bidderServiceClient.ListBidders(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Bidder item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBiddersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Bidder item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Bidder> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Bidder item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBiddersAsync</summary>
        public async Task ListBiddersRequestObjectAsync()
        {
            // Snippet: ListBiddersAsync(ListBiddersRequest, CallSettings)
            // Create client
            BidderServiceClient bidderServiceClient = await BidderServiceClient.CreateAsync();
            // Initialize request argument(s)
            ListBiddersRequest request = new ListBiddersRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedAsyncEnumerable<ListBiddersResponse, Bidder> response = bidderServiceClient.ListBiddersAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Bidder item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBiddersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Bidder item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Bidder> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Bidder item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBidders</summary>
        public void ListBidders()
        {
            // Snippet: ListBidders(string, string, int?, CallSettings)
            // Create client
            BidderServiceClient bidderServiceClient = BidderServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedEnumerable<ListBiddersResponse, Bidder> response = bidderServiceClient.ListBidders(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Bidder item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBiddersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Bidder item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Bidder> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Bidder item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBiddersAsync</summary>
        public async Task ListBiddersAsync()
        {
            // Snippet: ListBiddersAsync(string, string, int?, CallSettings)
            // Create client
            BidderServiceClient bidderServiceClient = await BidderServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedAsyncEnumerable<ListBiddersResponse, Bidder> response = bidderServiceClient.ListBiddersAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Bidder item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBiddersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Bidder item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Bidder> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Bidder item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBidders</summary>
        public void ListBiddersResourceNames()
        {
            // Snippet: ListBidders(NetworkName, string, int?, CallSettings)
            // Create client
            BidderServiceClient bidderServiceClient = BidderServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedEnumerable<ListBiddersResponse, Bidder> response = bidderServiceClient.ListBidders(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Bidder item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBiddersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Bidder item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Bidder> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Bidder item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBiddersAsync</summary>
        public async Task ListBiddersResourceNamesAsync()
        {
            // Snippet: ListBiddersAsync(NetworkName, string, int?, CallSettings)
            // Create client
            BidderServiceClient bidderServiceClient = await BidderServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedAsyncEnumerable<ListBiddersResponse, Bidder> response = bidderServiceClient.ListBiddersAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Bidder item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBiddersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Bidder item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Bidder> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Bidder item in singlePage)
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
