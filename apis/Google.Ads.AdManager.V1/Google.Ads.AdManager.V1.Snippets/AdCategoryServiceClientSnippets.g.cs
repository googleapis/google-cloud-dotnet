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
    public sealed class AllGeneratedAdCategoryServiceClientSnippets
    {
        /// <summary>Snippet for GetAdCategory</summary>
        public void GetAdCategoryRequestObject()
        {
            // Snippet: GetAdCategory(GetAdCategoryRequest, CallSettings)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = AdCategoryServiceClient.Create();
            // Initialize request argument(s)
            GetAdCategoryRequest request = new GetAdCategoryRequest
            {
                AdCategoryName = AdCategoryName.FromNetworkCodeAdCategory("[NETWORK_CODE]", "[AD_CATEGORY]"),
            };
            // Make the request
            AdCategory response = adCategoryServiceClient.GetAdCategory(request);
            // End snippet
        }

        /// <summary>Snippet for GetAdCategoryAsync</summary>
        public async Task GetAdCategoryRequestObjectAsync()
        {
            // Snippet: GetAdCategoryAsync(GetAdCategoryRequest, CallSettings)
            // Additional: GetAdCategoryAsync(GetAdCategoryRequest, CancellationToken)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = await AdCategoryServiceClient.CreateAsync();
            // Initialize request argument(s)
            GetAdCategoryRequest request = new GetAdCategoryRequest
            {
                AdCategoryName = AdCategoryName.FromNetworkCodeAdCategory("[NETWORK_CODE]", "[AD_CATEGORY]"),
            };
            // Make the request
            AdCategory response = await adCategoryServiceClient.GetAdCategoryAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetAdCategory</summary>
        public void GetAdCategory()
        {
            // Snippet: GetAdCategory(string, CallSettings)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = AdCategoryServiceClient.Create();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/adCategories/[AD_CATEGORY]";
            // Make the request
            AdCategory response = adCategoryServiceClient.GetAdCategory(name);
            // End snippet
        }

        /// <summary>Snippet for GetAdCategoryAsync</summary>
        public async Task GetAdCategoryAsync()
        {
            // Snippet: GetAdCategoryAsync(string, CallSettings)
            // Additional: GetAdCategoryAsync(string, CancellationToken)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = await AdCategoryServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/adCategories/[AD_CATEGORY]";
            // Make the request
            AdCategory response = await adCategoryServiceClient.GetAdCategoryAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetAdCategory</summary>
        public void GetAdCategoryResourceNames()
        {
            // Snippet: GetAdCategory(AdCategoryName, CallSettings)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = AdCategoryServiceClient.Create();
            // Initialize request argument(s)
            AdCategoryName name = AdCategoryName.FromNetworkCodeAdCategory("[NETWORK_CODE]", "[AD_CATEGORY]");
            // Make the request
            AdCategory response = adCategoryServiceClient.GetAdCategory(name);
            // End snippet
        }

        /// <summary>Snippet for GetAdCategoryAsync</summary>
        public async Task GetAdCategoryResourceNamesAsync()
        {
            // Snippet: GetAdCategoryAsync(AdCategoryName, CallSettings)
            // Additional: GetAdCategoryAsync(AdCategoryName, CancellationToken)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = await AdCategoryServiceClient.CreateAsync();
            // Initialize request argument(s)
            AdCategoryName name = AdCategoryName.FromNetworkCodeAdCategory("[NETWORK_CODE]", "[AD_CATEGORY]");
            // Make the request
            AdCategory response = await adCategoryServiceClient.GetAdCategoryAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListAdCategories</summary>
        public void ListAdCategoriesRequestObject()
        {
            // Snippet: ListAdCategories(ListAdCategoriesRequest, CallSettings)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = AdCategoryServiceClient.Create();
            // Initialize request argument(s)
            ListAdCategoriesRequest request = new ListAdCategoriesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedEnumerable<ListAdCategoriesResponse, AdCategory> response = adCategoryServiceClient.ListAdCategories(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (AdCategory item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAdCategoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdCategory item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdCategory> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdCategory item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdCategoriesAsync</summary>
        public async Task ListAdCategoriesRequestObjectAsync()
        {
            // Snippet: ListAdCategoriesAsync(ListAdCategoriesRequest, CallSettings)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = await AdCategoryServiceClient.CreateAsync();
            // Initialize request argument(s)
            ListAdCategoriesRequest request = new ListAdCategoriesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedAsyncEnumerable<ListAdCategoriesResponse, AdCategory> response = adCategoryServiceClient.ListAdCategoriesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (AdCategory item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAdCategoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdCategory item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdCategory> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdCategory item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdCategories</summary>
        public void ListAdCategories()
        {
            // Snippet: ListAdCategories(string, string, int?, CallSettings)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = AdCategoryServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedEnumerable<ListAdCategoriesResponse, AdCategory> response = adCategoryServiceClient.ListAdCategories(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (AdCategory item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAdCategoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdCategory item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdCategory> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdCategory item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdCategoriesAsync</summary>
        public async Task ListAdCategoriesAsync()
        {
            // Snippet: ListAdCategoriesAsync(string, string, int?, CallSettings)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = await AdCategoryServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedAsyncEnumerable<ListAdCategoriesResponse, AdCategory> response = adCategoryServiceClient.ListAdCategoriesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (AdCategory item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAdCategoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdCategory item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdCategory> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdCategory item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdCategories</summary>
        public void ListAdCategoriesResourceNames()
        {
            // Snippet: ListAdCategories(NetworkName, string, int?, CallSettings)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = AdCategoryServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedEnumerable<ListAdCategoriesResponse, AdCategory> response = adCategoryServiceClient.ListAdCategories(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (AdCategory item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListAdCategoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdCategory item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdCategory> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdCategory item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListAdCategoriesAsync</summary>
        public async Task ListAdCategoriesResourceNamesAsync()
        {
            // Snippet: ListAdCategoriesAsync(NetworkName, string, int?, CallSettings)
            // Create client
            AdCategoryServiceClient adCategoryServiceClient = await AdCategoryServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedAsyncEnumerable<ListAdCategoriesResponse, AdCategory> response = adCategoryServiceClient.ListAdCategoriesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (AdCategory item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListAdCategoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (AdCategory item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<AdCategory> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (AdCategory item in singlePage)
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
