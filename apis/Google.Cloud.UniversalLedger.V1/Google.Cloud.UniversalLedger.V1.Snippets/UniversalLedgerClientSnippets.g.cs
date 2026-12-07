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
    using Google.Api.Gax.ResourceNames;
    using Google.Cloud.UniversalLedger.V1;
    using Google.Protobuf;
    using System;
    using System.Threading.Tasks;

    /// <summary>Generated snippets.</summary>
    public sealed class AllGeneratedUniversalLedgerClientSnippets
    {
        /// <summary>Snippet for SubmitTransaction</summary>
        public void SubmitTransactionRequestObject()
        {
            // Snippet: SubmitTransaction(SubmitTransactionRequest, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            SubmitTransactionRequest request = new SubmitTransactionRequest
            {
                Endpoint = "",
                SerializedSignedTransaction = ByteString.Empty,
            };
            // Make the request
            SubmitTransactionResponse response = universalLedgerClient.SubmitTransaction(request);
            // End snippet
        }

        /// <summary>Snippet for SubmitTransactionAsync</summary>
        public async Task SubmitTransactionRequestObjectAsync()
        {
            // Snippet: SubmitTransactionAsync(SubmitTransactionRequest, CallSettings)
            // Additional: SubmitTransactionAsync(SubmitTransactionRequest, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            SubmitTransactionRequest request = new SubmitTransactionRequest
            {
                Endpoint = "",
                SerializedSignedTransaction = ByteString.Empty,
            };
            // Make the request
            SubmitTransactionResponse response = await universalLedgerClient.SubmitTransactionAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SubmitTransaction</summary>
        public void SubmitTransaction()
        {
            // Snippet: SubmitTransaction(string, ByteString, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            string endpoint = "";
            ByteString serializedSignedTransaction = ByteString.Empty;
            // Make the request
            SubmitTransactionResponse response = universalLedgerClient.SubmitTransaction(endpoint, serializedSignedTransaction);
            // End snippet
        }

        /// <summary>Snippet for SubmitTransactionAsync</summary>
        public async Task SubmitTransactionAsync()
        {
            // Snippet: SubmitTransactionAsync(string, ByteString, CallSettings)
            // Additional: SubmitTransactionAsync(string, ByteString, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            string endpoint = "";
            ByteString serializedSignedTransaction = ByteString.Empty;
            // Make the request
            SubmitTransactionResponse response = await universalLedgerClient.SubmitTransactionAsync(endpoint, serializedSignedTransaction);
            // End snippet
        }

        /// <summary>Snippet for ListEndpoints</summary>
        public void ListEndpointsRequestObject()
        {
            // Snippet: ListEndpoints(ListEndpointsRequest, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            ListEndpointsRequest request = new ListEndpointsRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            PagedEnumerable<ListEndpointsResponse, Endpoint> response = universalLedgerClient.ListEndpoints(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListEndpointsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for ListEndpointsAsync</summary>
        public async Task ListEndpointsRequestObjectAsync()
        {
            // Snippet: ListEndpointsAsync(ListEndpointsRequest, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            ListEndpointsRequest request = new ListEndpointsRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            PagedAsyncEnumerable<ListEndpointsResponse, Endpoint> response = universalLedgerClient.ListEndpointsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListEndpointsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for ListEndpoints</summary>
        public void ListEndpoints()
        {
            // Snippet: ListEndpoints(string, string, int?, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedEnumerable<ListEndpointsResponse, Endpoint> response = universalLedgerClient.ListEndpoints(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListEndpointsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for ListEndpointsAsync</summary>
        public async Task ListEndpointsAsync()
        {
            // Snippet: ListEndpointsAsync(string, string, int?, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedAsyncEnumerable<ListEndpointsResponse, Endpoint> response = universalLedgerClient.ListEndpointsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListEndpointsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for ListEndpoints</summary>
        public void ListEndpointsResourceNames()
        {
            // Snippet: ListEndpoints(LocationName, string, int?, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedEnumerable<ListEndpointsResponse, Endpoint> response = universalLedgerClient.ListEndpoints(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListEndpointsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for ListEndpointsAsync</summary>
        public async Task ListEndpointsResourceNamesAsync()
        {
            // Snippet: ListEndpointsAsync(LocationName, string, int?, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedAsyncEnumerable<ListEndpointsResponse, Endpoint> response = universalLedgerClient.ListEndpointsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Endpoint item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListEndpointsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for GetEndpoint</summary>
        public void GetEndpointRequestObject()
        {
            // Snippet: GetEndpoint(GetEndpointRequest, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            GetEndpointRequest request = new GetEndpointRequest
            {
                EndpointName = EndpointName.FromProjectLocationEndpoint("[PROJECT]", "[LOCATION]", "[ENDPOINT]"),
            };
            // Make the request
            Endpoint response = universalLedgerClient.GetEndpoint(request);
            // End snippet
        }

        /// <summary>Snippet for GetEndpointAsync</summary>
        public async Task GetEndpointRequestObjectAsync()
        {
            // Snippet: GetEndpointAsync(GetEndpointRequest, CallSettings)
            // Additional: GetEndpointAsync(GetEndpointRequest, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            GetEndpointRequest request = new GetEndpointRequest
            {
                EndpointName = EndpointName.FromProjectLocationEndpoint("[PROJECT]", "[LOCATION]", "[ENDPOINT]"),
            };
            // Make the request
            Endpoint response = await universalLedgerClient.GetEndpointAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetEndpoint</summary>
        public void GetEndpoint()
        {
            // Snippet: GetEndpoint(string, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/endpoints/[ENDPOINT]";
            // Make the request
            Endpoint response = universalLedgerClient.GetEndpoint(name);
            // End snippet
        }

        /// <summary>Snippet for GetEndpointAsync</summary>
        public async Task GetEndpointAsync()
        {
            // Snippet: GetEndpointAsync(string, CallSettings)
            // Additional: GetEndpointAsync(string, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/endpoints/[ENDPOINT]";
            // Make the request
            Endpoint response = await universalLedgerClient.GetEndpointAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetEndpoint</summary>
        public void GetEndpointResourceNames()
        {
            // Snippet: GetEndpoint(EndpointName, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            EndpointName name = EndpointName.FromProjectLocationEndpoint("[PROJECT]", "[LOCATION]", "[ENDPOINT]");
            // Make the request
            Endpoint response = universalLedgerClient.GetEndpoint(name);
            // End snippet
        }

        /// <summary>Snippet for GetEndpointAsync</summary>
        public async Task GetEndpointResourceNamesAsync()
        {
            // Snippet: GetEndpointAsync(EndpointName, CallSettings)
            // Additional: GetEndpointAsync(EndpointName, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            EndpointName name = EndpointName.FromProjectLocationEndpoint("[PROJECT]", "[LOCATION]", "[ENDPOINT]");
            // Make the request
            Endpoint response = await universalLedgerClient.GetEndpointAsync(name);
            // End snippet
        }

        /// <summary>Snippet for SubmitOperationalTransaction</summary>
        public void SubmitOperationalTransactionRequestObject()
        {
            // Snippet: SubmitOperationalTransaction(SubmitOperationalTransactionRequest, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            SubmitOperationalTransactionRequest request = new SubmitOperationalTransactionRequest
            {
                Endpoint = "",
                SerializedSignedOperationalTransaction = ByteString.Empty,
            };
            // Make the request
            SubmitOperationalTransactionResponse response = universalLedgerClient.SubmitOperationalTransaction(request);
            // End snippet
        }

        /// <summary>Snippet for SubmitOperationalTransactionAsync</summary>
        public async Task SubmitOperationalTransactionRequestObjectAsync()
        {
            // Snippet: SubmitOperationalTransactionAsync(SubmitOperationalTransactionRequest, CallSettings)
            // Additional: SubmitOperationalTransactionAsync(SubmitOperationalTransactionRequest, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            SubmitOperationalTransactionRequest request = new SubmitOperationalTransactionRequest
            {
                Endpoint = "",
                SerializedSignedOperationalTransaction = ByteString.Empty,
            };
            // Make the request
            SubmitOperationalTransactionResponse response = await universalLedgerClient.SubmitOperationalTransactionAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SubmitOperationalTransaction</summary>
        public void SubmitOperationalTransaction()
        {
            // Snippet: SubmitOperationalTransaction(string, ByteString, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            string endpoint = "";
            ByteString serializedSignedOperationalTransaction = ByteString.Empty;
            // Make the request
            SubmitOperationalTransactionResponse response = universalLedgerClient.SubmitOperationalTransaction(endpoint, serializedSignedOperationalTransaction);
            // End snippet
        }

        /// <summary>Snippet for SubmitOperationalTransactionAsync</summary>
        public async Task SubmitOperationalTransactionAsync()
        {
            // Snippet: SubmitOperationalTransactionAsync(string, ByteString, CallSettings)
            // Additional: SubmitOperationalTransactionAsync(string, ByteString, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            string endpoint = "";
            ByteString serializedSignedOperationalTransaction = ByteString.Empty;
            // Make the request
            SubmitOperationalTransactionResponse response = await universalLedgerClient.SubmitOperationalTransactionAsync(endpoint, serializedSignedOperationalTransaction);
            // End snippet
        }

        /// <summary>Snippet for QueryTransactionState</summary>
        public void QueryTransactionStateRequestObject()
        {
            // Snippet: QueryTransactionState(QueryTransactionStateRequest, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            QueryTransactionStateRequest request = new QueryTransactionStateRequest
            {
                Endpoint = "",
                TransactionDigestHex = "",
            };
            // Make the request
#pragma warning disable CS0612
            QueryTransactionStateResponse response = universalLedgerClient.QueryTransactionState(request);
#pragma warning restore CS0612
            // End snippet
        }

        /// <summary>Snippet for QueryTransactionStateAsync</summary>
        public async Task QueryTransactionStateRequestObjectAsync()
        {
            // Snippet: QueryTransactionStateAsync(QueryTransactionStateRequest, CallSettings)
            // Additional: QueryTransactionStateAsync(QueryTransactionStateRequest, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            QueryTransactionStateRequest request = new QueryTransactionStateRequest
            {
                Endpoint = "",
                TransactionDigestHex = "",
            };
            // Make the request
#pragma warning disable CS0612
            QueryTransactionStateResponse response = await universalLedgerClient.QueryTransactionStateAsync(request);
#pragma warning restore CS0612
            // End snippet
        }

        /// <summary>Snippet for QueryTransactionState</summary>
        public void QueryTransactionState()
        {
            // Snippet: QueryTransactionState(string, string, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            string endpoint = "";
            string transactionDigestHex = "";
            // Make the request
#pragma warning disable CS0612
            QueryTransactionStateResponse response = universalLedgerClient.QueryTransactionState(endpoint, transactionDigestHex);
#pragma warning restore CS0612
            // End snippet
        }

        /// <summary>Snippet for QueryTransactionStateAsync</summary>
        public async Task QueryTransactionStateAsync()
        {
            // Snippet: QueryTransactionStateAsync(string, string, CallSettings)
            // Additional: QueryTransactionStateAsync(string, string, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            string endpoint = "";
            string transactionDigestHex = "";
            // Make the request
#pragma warning disable CS0612
            QueryTransactionStateResponse response = await universalLedgerClient.QueryTransactionStateAsync(endpoint, transactionDigestHex);
#pragma warning restore CS0612
            // End snippet
        }

        /// <summary>Snippet for QueryAccount</summary>
        public void QueryAccountRequestObject()
        {
            // Snippet: QueryAccount(QueryAccountRequest, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            QueryAccountRequest request = new QueryAccountRequest
            {
                Endpoint = "",
                AccountId = "",
                RoundId = 0L,
            };
            // Make the request
#pragma warning disable CS0612
            QueryAccountResponse response = universalLedgerClient.QueryAccount(request);
#pragma warning restore CS0612
            // End snippet
        }

        /// <summary>Snippet for QueryAccountAsync</summary>
        public async Task QueryAccountRequestObjectAsync()
        {
            // Snippet: QueryAccountAsync(QueryAccountRequest, CallSettings)
            // Additional: QueryAccountAsync(QueryAccountRequest, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            QueryAccountRequest request = new QueryAccountRequest
            {
                Endpoint = "",
                AccountId = "",
                RoundId = 0L,
            };
            // Make the request
#pragma warning disable CS0612
            QueryAccountResponse response = await universalLedgerClient.QueryAccountAsync(request);
#pragma warning restore CS0612
            // End snippet
        }

        /// <summary>Snippet for QueryAccount</summary>
        public void QueryAccount()
        {
            // Snippet: QueryAccount(string, string, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            string endpoint = "";
            string accountId = "";
            // Make the request
#pragma warning disable CS0612
            QueryAccountResponse response = universalLedgerClient.QueryAccount(endpoint, accountId);
#pragma warning restore CS0612
            // End snippet
        }

        /// <summary>Snippet for QueryAccountAsync</summary>
        public async Task QueryAccountAsync()
        {
            // Snippet: QueryAccountAsync(string, string, CallSettings)
            // Additional: QueryAccountAsync(string, string, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            string endpoint = "";
            string accountId = "";
            // Make the request
#pragma warning disable CS0612
            QueryAccountResponse response = await universalLedgerClient.QueryAccountAsync(endpoint, accountId);
#pragma warning restore CS0612
            // End snippet
        }

        /// <summary>Snippet for QueryData</summary>
        public void QueryDataRequestObject()
        {
            // Snippet: QueryData(QueryDataRequest, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            QueryDataRequest request = new QueryDataRequest
            {
                Endpoint = "",
                SerializedSignedQueryRequest = ByteString.Empty,
            };
            // Make the request
            QueryDataResponse response = universalLedgerClient.QueryData(request);
            // End snippet
        }

        /// <summary>Snippet for QueryDataAsync</summary>
        public async Task QueryDataRequestObjectAsync()
        {
            // Snippet: QueryDataAsync(QueryDataRequest, CallSettings)
            // Additional: QueryDataAsync(QueryDataRequest, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            QueryDataRequest request = new QueryDataRequest
            {
                Endpoint = "",
                SerializedSignedQueryRequest = ByteString.Empty,
            };
            // Make the request
            QueryDataResponse response = await universalLedgerClient.QueryDataAsync(request);
            // End snippet
        }

        /// <summary>Snippet for QueryData</summary>
        public void QueryData()
        {
            // Snippet: QueryData(string, ByteString, CallSettings)
            // Create client
            UniversalLedgerClient universalLedgerClient = UniversalLedgerClient.Create();
            // Initialize request argument(s)
            string endpoint = "";
            ByteString serializedSignedQueryRequest = ByteString.Empty;
            // Make the request
            QueryDataResponse response = universalLedgerClient.QueryData(endpoint, serializedSignedQueryRequest);
            // End snippet
        }

        /// <summary>Snippet for QueryDataAsync</summary>
        public async Task QueryDataAsync()
        {
            // Snippet: QueryDataAsync(string, ByteString, CallSettings)
            // Additional: QueryDataAsync(string, ByteString, CancellationToken)
            // Create client
            UniversalLedgerClient universalLedgerClient = await UniversalLedgerClient.CreateAsync();
            // Initialize request argument(s)
            string endpoint = "";
            ByteString serializedSignedQueryRequest = ByteString.Empty;
            // Make the request
            QueryDataResponse response = await universalLedgerClient.QueryDataAsync(endpoint, serializedSignedQueryRequest);
            // End snippet
        }
    }
}
