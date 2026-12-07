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
    using Google.Cloud.Dataproc.V1;
    using Google.LongRunning;
    using Google.Protobuf.WellKnownTypes;
    using System;
    using System.Threading.Tasks;

    /// <summary>Generated snippets.</summary>
    public sealed class AllGeneratedBatchControllerClientSnippets
    {
        /// <summary>Snippet for CreateBatch</summary>
        public void CreateBatchRequestObject()
        {
            // Snippet: CreateBatch(CreateBatchRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            CreateBatchRequest request = new CreateBatchRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                Batch = new Batch(),
                BatchId = "",
                RequestId = "",
            };
            // Make the request
            Operation<Batch, BatchOperationMetadata> response = batchControllerClient.CreateBatch(request);

            // Poll until the returned long-running operation is complete
            Operation<Batch, BatchOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Batch result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Batch, BatchOperationMetadata> retrievedResponse = batchControllerClient.PollOnceCreateBatch(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Batch retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBatchAsync</summary>
        public async Task CreateBatchRequestObjectAsync()
        {
            // Snippet: CreateBatchAsync(CreateBatchRequest, CallSettings)
            // Additional: CreateBatchAsync(CreateBatchRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            CreateBatchRequest request = new CreateBatchRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                Batch = new Batch(),
                BatchId = "",
                RequestId = "",
            };
            // Make the request
            Operation<Batch, BatchOperationMetadata> response = await batchControllerClient.CreateBatchAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Batch, BatchOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Batch result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Batch, BatchOperationMetadata> retrievedResponse = await batchControllerClient.PollOnceCreateBatchAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Batch retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBatch</summary>
        public void CreateBatch()
        {
            // Snippet: CreateBatch(string, Batch, string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            Batch batch = new Batch();
            string batchId = "";
            // Make the request
            Operation<Batch, BatchOperationMetadata> response = batchControllerClient.CreateBatch(parent, batch, batchId);

            // Poll until the returned long-running operation is complete
            Operation<Batch, BatchOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Batch result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Batch, BatchOperationMetadata> retrievedResponse = batchControllerClient.PollOnceCreateBatch(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Batch retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBatchAsync</summary>
        public async Task CreateBatchAsync()
        {
            // Snippet: CreateBatchAsync(string, Batch, string, CallSettings)
            // Additional: CreateBatchAsync(string, Batch, string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            Batch batch = new Batch();
            string batchId = "";
            // Make the request
            Operation<Batch, BatchOperationMetadata> response = await batchControllerClient.CreateBatchAsync(parent, batch, batchId);

            // Poll until the returned long-running operation is complete
            Operation<Batch, BatchOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Batch result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Batch, BatchOperationMetadata> retrievedResponse = await batchControllerClient.PollOnceCreateBatchAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Batch retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBatch</summary>
        public void CreateBatchResourceNames()
        {
            // Snippet: CreateBatch(LocationName, Batch, string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            Batch batch = new Batch();
            string batchId = "";
            // Make the request
            Operation<Batch, BatchOperationMetadata> response = batchControllerClient.CreateBatch(parent, batch, batchId);

            // Poll until the returned long-running operation is complete
            Operation<Batch, BatchOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Batch result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Batch, BatchOperationMetadata> retrievedResponse = batchControllerClient.PollOnceCreateBatch(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Batch retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBatchAsync</summary>
        public async Task CreateBatchResourceNamesAsync()
        {
            // Snippet: CreateBatchAsync(LocationName, Batch, string, CallSettings)
            // Additional: CreateBatchAsync(LocationName, Batch, string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            Batch batch = new Batch();
            string batchId = "";
            // Make the request
            Operation<Batch, BatchOperationMetadata> response = await batchControllerClient.CreateBatchAsync(parent, batch, batchId);

            // Poll until the returned long-running operation is complete
            Operation<Batch, BatchOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Batch result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Batch, BatchOperationMetadata> retrievedResponse = await batchControllerClient.PollOnceCreateBatchAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Batch retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for GetBatch</summary>
        public void GetBatchRequestObject()
        {
            // Snippet: GetBatch(GetBatchRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            GetBatchRequest request = new GetBatchRequest
            {
                BatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            Batch response = batchControllerClient.GetBatch(request);
            // End snippet
        }

        /// <summary>Snippet for GetBatchAsync</summary>
        public async Task GetBatchRequestObjectAsync()
        {
            // Snippet: GetBatchAsync(GetBatchRequest, CallSettings)
            // Additional: GetBatchAsync(GetBatchRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            GetBatchRequest request = new GetBatchRequest
            {
                BatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            Batch response = await batchControllerClient.GetBatchAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetBatch</summary>
        public void GetBatch()
        {
            // Snippet: GetBatch(string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            Batch response = batchControllerClient.GetBatch(name);
            // End snippet
        }

        /// <summary>Snippet for GetBatchAsync</summary>
        public async Task GetBatchAsync()
        {
            // Snippet: GetBatchAsync(string, CallSettings)
            // Additional: GetBatchAsync(string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            Batch response = await batchControllerClient.GetBatchAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetBatch</summary>
        public void GetBatchResourceNames()
        {
            // Snippet: GetBatch(BatchName, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            BatchName name = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            Batch response = batchControllerClient.GetBatch(name);
            // End snippet
        }

        /// <summary>Snippet for GetBatchAsync</summary>
        public async Task GetBatchResourceNamesAsync()
        {
            // Snippet: GetBatchAsync(BatchName, CallSettings)
            // Additional: GetBatchAsync(BatchName, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            BatchName name = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            Batch response = await batchControllerClient.GetBatchAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListBatches</summary>
        public void ListBatchesRequestObject()
        {
            // Snippet: ListBatches(ListBatchesRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            ListBatchesRequest request = new ListBatchesRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                Filter = "",
                OrderBy = "",
            };
            // Make the request
            PagedEnumerable<ListBatchesResponse, Batch> response = batchControllerClient.ListBatches(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Batch item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBatchesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Batch item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Batch> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Batch item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBatchesAsync</summary>
        public async Task ListBatchesRequestObjectAsync()
        {
            // Snippet: ListBatchesAsync(ListBatchesRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            ListBatchesRequest request = new ListBatchesRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                Filter = "",
                OrderBy = "",
            };
            // Make the request
            PagedAsyncEnumerable<ListBatchesResponse, Batch> response = batchControllerClient.ListBatchesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Batch item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBatchesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Batch item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Batch> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Batch item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBatches</summary>
        public void ListBatches()
        {
            // Snippet: ListBatches(string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedEnumerable<ListBatchesResponse, Batch> response = batchControllerClient.ListBatches(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Batch item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBatchesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Batch item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Batch> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Batch item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBatchesAsync</summary>
        public async Task ListBatchesAsync()
        {
            // Snippet: ListBatchesAsync(string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedAsyncEnumerable<ListBatchesResponse, Batch> response = batchControllerClient.ListBatchesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Batch item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBatchesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Batch item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Batch> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Batch item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBatches</summary>
        public void ListBatchesResourceNames()
        {
            // Snippet: ListBatches(LocationName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedEnumerable<ListBatchesResponse, Batch> response = batchControllerClient.ListBatches(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Batch item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBatchesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Batch item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Batch> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Batch item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBatchesAsync</summary>
        public async Task ListBatchesResourceNamesAsync()
        {
            // Snippet: ListBatchesAsync(LocationName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedAsyncEnumerable<ListBatchesResponse, Batch> response = batchControllerClient.ListBatchesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Batch item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBatchesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Batch item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Batch> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Batch item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for DeleteBatch</summary>
        public void DeleteBatchRequestObject()
        {
            // Snippet: DeleteBatch(DeleteBatchRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            DeleteBatchRequest request = new DeleteBatchRequest
            {
                BatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            batchControllerClient.DeleteBatch(request);
            // End snippet
        }

        /// <summary>Snippet for DeleteBatchAsync</summary>
        public async Task DeleteBatchRequestObjectAsync()
        {
            // Snippet: DeleteBatchAsync(DeleteBatchRequest, CallSettings)
            // Additional: DeleteBatchAsync(DeleteBatchRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            DeleteBatchRequest request = new DeleteBatchRequest
            {
                BatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            await batchControllerClient.DeleteBatchAsync(request);
            // End snippet
        }

        /// <summary>Snippet for DeleteBatch</summary>
        public void DeleteBatch()
        {
            // Snippet: DeleteBatch(string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            batchControllerClient.DeleteBatch(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteBatchAsync</summary>
        public async Task DeleteBatchAsync()
        {
            // Snippet: DeleteBatchAsync(string, CallSettings)
            // Additional: DeleteBatchAsync(string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            await batchControllerClient.DeleteBatchAsync(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteBatch</summary>
        public void DeleteBatchResourceNames()
        {
            // Snippet: DeleteBatch(BatchName, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            BatchName name = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            batchControllerClient.DeleteBatch(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteBatchAsync</summary>
        public async Task DeleteBatchResourceNamesAsync()
        {
            // Snippet: DeleteBatchAsync(BatchName, CallSettings)
            // Additional: DeleteBatchAsync(BatchName, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            BatchName name = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            await batchControllerClient.DeleteBatchAsync(name);
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplications</summary>
        public void SearchSparkApplicationsRequestObject()
        {
            // Snippet: SearchSparkApplications(SearchSparkApplicationsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SearchSparkApplicationsRequest request = new SearchSparkApplicationsRequest
            {
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            PagedEnumerable<SearchSparkApplicationsResponse, SparkApplication> response = batchControllerClient.SearchSparkApplications(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SparkApplication item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SparkApplication> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SparkApplication item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationsAsync</summary>
        public async Task SearchSparkApplicationsRequestObjectAsync()
        {
            // Snippet: SearchSparkApplicationsAsync(SearchSparkApplicationsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSparkApplicationsRequest request = new SearchSparkApplicationsRequest
            {
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationsResponse, SparkApplication> response = batchControllerClient.SearchSparkApplicationsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SparkApplication item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SparkApplication> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SparkApplication item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplications</summary>
        public void SearchSparkApplications()
        {
            // Snippet: SearchSparkApplications(string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedEnumerable<SearchSparkApplicationsResponse, SparkApplication> response = batchControllerClient.SearchSparkApplications(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SparkApplication item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SparkApplication> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SparkApplication item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationsAsync</summary>
        public async Task SearchSparkApplicationsAsync()
        {
            // Snippet: SearchSparkApplicationsAsync(string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationsResponse, SparkApplication> response = batchControllerClient.SearchSparkApplicationsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SparkApplication item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SparkApplication> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SparkApplication item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplications</summary>
        public void SearchSparkApplicationsResourceNames()
        {
            // Snippet: SearchSparkApplications(BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedEnumerable<SearchSparkApplicationsResponse, SparkApplication> response = batchControllerClient.SearchSparkApplications(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SparkApplication item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SparkApplication> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SparkApplication item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationsAsync</summary>
        public async Task SearchSparkApplicationsResourceNamesAsync()
        {
            // Snippet: SearchSparkApplicationsAsync(BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationsResponse, SparkApplication> response = batchControllerClient.SearchSparkApplicationsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SparkApplication item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SparkApplication> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SparkApplication item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplication</summary>
        public void AccessSparkApplicationRequestObject()
        {
            // Snippet: AccessSparkApplication(AccessSparkApplicationRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            AccessSparkApplicationRequest request = new AccessSparkApplicationRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            AccessSparkApplicationResponse response = batchControllerClient.AccessSparkApplication(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationAsync</summary>
        public async Task AccessSparkApplicationRequestObjectAsync()
        {
            // Snippet: AccessSparkApplicationAsync(AccessSparkApplicationRequest, CallSettings)
            // Additional: AccessSparkApplicationAsync(AccessSparkApplicationRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSparkApplicationRequest request = new AccessSparkApplicationRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            AccessSparkApplicationResponse response = await batchControllerClient.AccessSparkApplicationAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplication</summary>
        public void AccessSparkApplication()
        {
            // Snippet: AccessSparkApplication(string, string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            AccessSparkApplicationResponse response = batchControllerClient.AccessSparkApplication(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationAsync</summary>
        public async Task AccessSparkApplicationAsync()
        {
            // Snippet: AccessSparkApplicationAsync(string, string, CallSettings)
            // Additional: AccessSparkApplicationAsync(string, string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            AccessSparkApplicationResponse response = await batchControllerClient.AccessSparkApplicationAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplication</summary>
        public void AccessSparkApplicationResourceNames()
        {
            // Snippet: AccessSparkApplication(SparkApplicationName, BatchName, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            AccessSparkApplicationResponse response = batchControllerClient.AccessSparkApplication(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationAsync</summary>
        public async Task AccessSparkApplicationResourceNamesAsync()
        {
            // Snippet: AccessSparkApplicationAsync(SparkApplicationName, BatchName, CallSettings)
            // Additional: AccessSparkApplicationAsync(SparkApplicationName, BatchName, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            AccessSparkApplicationResponse response = await batchControllerClient.AccessSparkApplicationAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationJobs</summary>
        public void SearchSparkApplicationJobsRequestObject()
        {
            // Snippet: SearchSparkApplicationJobs(SearchSparkApplicationJobsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SearchSparkApplicationJobsRequest request = new SearchSparkApplicationJobsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                JobStatus = JobExecutionStatus.Unspecified,
            };
            // Make the request
            PagedEnumerable<SearchSparkApplicationJobsResponse, JobData> response = batchControllerClient.SearchSparkApplicationJobs(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationJobsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (JobData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<JobData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (JobData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationJobsAsync</summary>
        public async Task SearchSparkApplicationJobsRequestObjectAsync()
        {
            // Snippet: SearchSparkApplicationJobsAsync(SearchSparkApplicationJobsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSparkApplicationJobsRequest request = new SearchSparkApplicationJobsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                JobStatus = JobExecutionStatus.Unspecified,
            };
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationJobsResponse, JobData> response = batchControllerClient.SearchSparkApplicationJobsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationJobsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (JobData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<JobData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (JobData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationJobs</summary>
        public void SearchSparkApplicationJobs()
        {
            // Snippet: SearchSparkApplicationJobs(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedEnumerable<SearchSparkApplicationJobsResponse, JobData> response = batchControllerClient.SearchSparkApplicationJobs(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationJobsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (JobData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<JobData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (JobData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationJobsAsync</summary>
        public async Task SearchSparkApplicationJobsAsync()
        {
            // Snippet: SearchSparkApplicationJobsAsync(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationJobsResponse, JobData> response = batchControllerClient.SearchSparkApplicationJobsAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationJobsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (JobData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<JobData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (JobData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationJobs</summary>
        public void SearchSparkApplicationJobsResourceNames()
        {
            // Snippet: SearchSparkApplicationJobs(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedEnumerable<SearchSparkApplicationJobsResponse, JobData> response = batchControllerClient.SearchSparkApplicationJobs(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationJobsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (JobData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<JobData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (JobData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationJobsAsync</summary>
        public async Task SearchSparkApplicationJobsResourceNamesAsync()
        {
            // Snippet: SearchSparkApplicationJobsAsync(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationJobsResponse, JobData> response = batchControllerClient.SearchSparkApplicationJobsAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationJobsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (JobData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<JobData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (JobData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationJob</summary>
        public void AccessSparkApplicationJobRequestObject()
        {
            // Snippet: AccessSparkApplicationJob(AccessSparkApplicationJobRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            AccessSparkApplicationJobRequest request = new AccessSparkApplicationJobRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                JobId = 0L,
            };
            // Make the request
            AccessSparkApplicationJobResponse response = batchControllerClient.AccessSparkApplicationJob(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationJobAsync</summary>
        public async Task AccessSparkApplicationJobRequestObjectAsync()
        {
            // Snippet: AccessSparkApplicationJobAsync(AccessSparkApplicationJobRequest, CallSettings)
            // Additional: AccessSparkApplicationJobAsync(AccessSparkApplicationJobRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSparkApplicationJobRequest request = new AccessSparkApplicationJobRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                JobId = 0L,
            };
            // Make the request
            AccessSparkApplicationJobResponse response = await batchControllerClient.AccessSparkApplicationJobAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationJob</summary>
        public void AccessSparkApplicationJob()
        {
            // Snippet: AccessSparkApplicationJob(string, string, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long jobId = 0L;
            // Make the request
            AccessSparkApplicationJobResponse response = batchControllerClient.AccessSparkApplicationJob(name, parent, jobId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationJobAsync</summary>
        public async Task AccessSparkApplicationJobAsync()
        {
            // Snippet: AccessSparkApplicationJobAsync(string, string, long, CallSettings)
            // Additional: AccessSparkApplicationJobAsync(string, string, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long jobId = 0L;
            // Make the request
            AccessSparkApplicationJobResponse response = await batchControllerClient.AccessSparkApplicationJobAsync(name, parent, jobId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationJob</summary>
        public void AccessSparkApplicationJobResourceNames()
        {
            // Snippet: AccessSparkApplicationJob(SparkApplicationName, BatchName, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long jobId = 0L;
            // Make the request
            AccessSparkApplicationJobResponse response = batchControllerClient.AccessSparkApplicationJob(name, parent, jobId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationJobAsync</summary>
        public async Task AccessSparkApplicationJobResourceNamesAsync()
        {
            // Snippet: AccessSparkApplicationJobAsync(SparkApplicationName, BatchName, long, CallSettings)
            // Additional: AccessSparkApplicationJobAsync(SparkApplicationName, BatchName, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long jobId = 0L;
            // Make the request
            AccessSparkApplicationJobResponse response = await batchControllerClient.AccessSparkApplicationJobAsync(name, parent, jobId);
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStages</summary>
        public void SearchSparkApplicationStagesRequestObject()
        {
            // Snippet: SearchSparkApplicationStages(SearchSparkApplicationStagesRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SearchSparkApplicationStagesRequest request = new SearchSparkApplicationStagesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageStatus = StageStatus.Unspecified,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            PagedEnumerable<SearchSparkApplicationStagesResponse, StageData> response = batchControllerClient.SearchSparkApplicationStages(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationStagesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStagesAsync</summary>
        public async Task SearchSparkApplicationStagesRequestObjectAsync()
        {
            // Snippet: SearchSparkApplicationStagesAsync(SearchSparkApplicationStagesRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSparkApplicationStagesRequest request = new SearchSparkApplicationStagesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageStatus = StageStatus.Unspecified,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationStagesResponse, StageData> response = batchControllerClient.SearchSparkApplicationStagesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationStagesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStages</summary>
        public void SearchSparkApplicationStages()
        {
            // Snippet: SearchSparkApplicationStages(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedEnumerable<SearchSparkApplicationStagesResponse, StageData> response = batchControllerClient.SearchSparkApplicationStages(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationStagesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStagesAsync</summary>
        public async Task SearchSparkApplicationStagesAsync()
        {
            // Snippet: SearchSparkApplicationStagesAsync(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationStagesResponse, StageData> response = batchControllerClient.SearchSparkApplicationStagesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationStagesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStages</summary>
        public void SearchSparkApplicationStagesResourceNames()
        {
            // Snippet: SearchSparkApplicationStages(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedEnumerable<SearchSparkApplicationStagesResponse, StageData> response = batchControllerClient.SearchSparkApplicationStages(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationStagesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStagesAsync</summary>
        public async Task SearchSparkApplicationStagesResourceNamesAsync()
        {
            // Snippet: SearchSparkApplicationStagesAsync(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationStagesResponse, StageData> response = batchControllerClient.SearchSparkApplicationStagesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationStagesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttempts</summary>
        public void SearchSparkApplicationStageAttemptsRequestObject()
        {
            // Snippet: SearchSparkApplicationStageAttempts(SearchSparkApplicationStageAttemptsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SearchSparkApplicationStageAttemptsRequest request = new SearchSparkApplicationStageAttemptsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            PagedEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> response = batchControllerClient.SearchSparkApplicationStageAttempts(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttemptsAsync</summary>
        public async Task SearchSparkApplicationStageAttemptsRequestObjectAsync()
        {
            // Snippet: SearchSparkApplicationStageAttemptsAsync(SearchSparkApplicationStageAttemptsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSparkApplicationStageAttemptsRequest request = new SearchSparkApplicationStageAttemptsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> response = batchControllerClient.SearchSparkApplicationStageAttemptsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttempts</summary>
        public void SearchSparkApplicationStageAttempts()
        {
            // Snippet: SearchSparkApplicationStageAttempts(string, string, long, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            // Make the request
            PagedEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> response = batchControllerClient.SearchSparkApplicationStageAttempts(name, parent, stageId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttemptsAsync</summary>
        public async Task SearchSparkApplicationStageAttemptsAsync()
        {
            // Snippet: SearchSparkApplicationStageAttemptsAsync(string, string, long, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> response = batchControllerClient.SearchSparkApplicationStageAttemptsAsync(name, parent, stageId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttempts</summary>
        public void SearchSparkApplicationStageAttemptsResourceNames()
        {
            // Snippet: SearchSparkApplicationStageAttempts(SparkApplicationName, BatchName, long, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            // Make the request
            PagedEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> response = batchControllerClient.SearchSparkApplicationStageAttempts(name, parent, stageId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttemptsAsync</summary>
        public async Task SearchSparkApplicationStageAttemptsResourceNamesAsync()
        {
            // Snippet: SearchSparkApplicationStageAttemptsAsync(SparkApplicationName, BatchName, long, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationStageAttemptsResponse, StageData> response = batchControllerClient.SearchSparkApplicationStageAttemptsAsync(name, parent, stageId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (StageData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<StageData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (StageData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageAttempt</summary>
        public void AccessSparkApplicationStageAttemptRequestObject()
        {
            // Snippet: AccessSparkApplicationStageAttempt(AccessSparkApplicationStageAttemptRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            AccessSparkApplicationStageAttemptRequest request = new AccessSparkApplicationStageAttemptRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                StageAttemptId = 0,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            AccessSparkApplicationStageAttemptResponse response = batchControllerClient.AccessSparkApplicationStageAttempt(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageAttemptAsync</summary>
        public async Task AccessSparkApplicationStageAttemptRequestObjectAsync()
        {
            // Snippet: AccessSparkApplicationStageAttemptAsync(AccessSparkApplicationStageAttemptRequest, CallSettings)
            // Additional: AccessSparkApplicationStageAttemptAsync(AccessSparkApplicationStageAttemptRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSparkApplicationStageAttemptRequest request = new AccessSparkApplicationStageAttemptRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                StageAttemptId = 0,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            AccessSparkApplicationStageAttemptResponse response = await batchControllerClient.AccessSparkApplicationStageAttemptAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageAttempt</summary>
        public void AccessSparkApplicationStageAttempt()
        {
            // Snippet: AccessSparkApplicationStageAttempt(string, string, long, int, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            AccessSparkApplicationStageAttemptResponse response = batchControllerClient.AccessSparkApplicationStageAttempt(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageAttemptAsync</summary>
        public async Task AccessSparkApplicationStageAttemptAsync()
        {
            // Snippet: AccessSparkApplicationStageAttemptAsync(string, string, long, int, CallSettings)
            // Additional: AccessSparkApplicationStageAttemptAsync(string, string, long, int, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            AccessSparkApplicationStageAttemptResponse response = await batchControllerClient.AccessSparkApplicationStageAttemptAsync(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageAttempt</summary>
        public void AccessSparkApplicationStageAttemptResourceNames()
        {
            // Snippet: AccessSparkApplicationStageAttempt(SparkApplicationName, BatchName, long, int, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            AccessSparkApplicationStageAttemptResponse response = batchControllerClient.AccessSparkApplicationStageAttempt(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageAttemptAsync</summary>
        public async Task AccessSparkApplicationStageAttemptResourceNamesAsync()
        {
            // Snippet: AccessSparkApplicationStageAttemptAsync(SparkApplicationName, BatchName, long, int, CallSettings)
            // Additional: AccessSparkApplicationStageAttemptAsync(SparkApplicationName, BatchName, long, int, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            AccessSparkApplicationStageAttemptResponse response = await batchControllerClient.AccessSparkApplicationStageAttemptAsync(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttemptTasks</summary>
        public void SearchSparkApplicationStageAttemptTasksRequestObject()
        {
            // Snippet: SearchSparkApplicationStageAttemptTasks(SearchSparkApplicationStageAttemptTasksRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SearchSparkApplicationStageAttemptTasksRequest request = new SearchSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            PagedEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> response = batchControllerClient.SearchSparkApplicationStageAttemptTasks(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (TaskData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<TaskData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (TaskData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SearchSparkApplicationStageAttemptTasksRequestObjectAsync()
        {
            // Snippet: SearchSparkApplicationStageAttemptTasksAsync(SearchSparkApplicationStageAttemptTasksRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSparkApplicationStageAttemptTasksRequest request = new SearchSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> response = batchControllerClient.SearchSparkApplicationStageAttemptTasksAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (TaskData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<TaskData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (TaskData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttemptTasks</summary>
        public void SearchSparkApplicationStageAttemptTasks()
        {
            // Snippet: SearchSparkApplicationStageAttemptTasks(string, string, long, int, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> response = batchControllerClient.SearchSparkApplicationStageAttemptTasks(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (TaskData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<TaskData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (TaskData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SearchSparkApplicationStageAttemptTasksAsync()
        {
            // Snippet: SearchSparkApplicationStageAttemptTasksAsync(string, string, long, int, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> response = batchControllerClient.SearchSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (TaskData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<TaskData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (TaskData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttemptTasks</summary>
        public void SearchSparkApplicationStageAttemptTasksResourceNames()
        {
            // Snippet: SearchSparkApplicationStageAttemptTasks(SparkApplicationName, BatchName, long, int, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> response = batchControllerClient.SearchSparkApplicationStageAttemptTasks(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (TaskData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<TaskData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (TaskData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SearchSparkApplicationStageAttemptTasksResourceNamesAsync()
        {
            // Snippet: SearchSparkApplicationStageAttemptTasksAsync(SparkApplicationName, BatchName, long, int, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationStageAttemptTasksResponse, TaskData> response = batchControllerClient.SearchSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (TaskData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<TaskData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (TaskData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutors</summary>
        public void SearchSparkApplicationExecutorsRequestObject()
        {
            // Snippet: SearchSparkApplicationExecutors(SearchSparkApplicationExecutorsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SearchSparkApplicationExecutorsRequest request = new SearchSparkApplicationExecutorsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                ExecutorStatus = ExecutorStatus.Unspecified,
            };
            // Make the request
            PagedEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> response = batchControllerClient.SearchSparkApplicationExecutors(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationExecutorsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorSummary> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutorsAsync</summary>
        public async Task SearchSparkApplicationExecutorsRequestObjectAsync()
        {
            // Snippet: SearchSparkApplicationExecutorsAsync(SearchSparkApplicationExecutorsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSparkApplicationExecutorsRequest request = new SearchSparkApplicationExecutorsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                ExecutorStatus = ExecutorStatus.Unspecified,
            };
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> response = batchControllerClient.SearchSparkApplicationExecutorsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationExecutorsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorSummary> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutors</summary>
        public void SearchSparkApplicationExecutors()
        {
            // Snippet: SearchSparkApplicationExecutors(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> response = batchControllerClient.SearchSparkApplicationExecutors(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationExecutorsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorSummary> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutorsAsync</summary>
        public async Task SearchSparkApplicationExecutorsAsync()
        {
            // Snippet: SearchSparkApplicationExecutorsAsync(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> response = batchControllerClient.SearchSparkApplicationExecutorsAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationExecutorsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorSummary> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutors</summary>
        public void SearchSparkApplicationExecutorsResourceNames()
        {
            // Snippet: SearchSparkApplicationExecutors(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> response = batchControllerClient.SearchSparkApplicationExecutors(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationExecutorsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorSummary> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutorsAsync</summary>
        public async Task SearchSparkApplicationExecutorsResourceNamesAsync()
        {
            // Snippet: SearchSparkApplicationExecutorsAsync(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationExecutorsResponse, ExecutorSummary> response = batchControllerClient.SearchSparkApplicationExecutorsAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationExecutorsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorSummary> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutorStageSummary</summary>
        public void SearchSparkApplicationExecutorStageSummaryRequestObject()
        {
            // Snippet: SearchSparkApplicationExecutorStageSummary(SearchSparkApplicationExecutorStageSummaryRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SearchSparkApplicationExecutorStageSummaryRequest request = new SearchSparkApplicationExecutorStageSummaryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            PagedEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = batchControllerClient.SearchSparkApplicationExecutorStageSummary(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorStageSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorStageSummary> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorStageSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutorStageSummaryAsync</summary>
        public async Task SearchSparkApplicationExecutorStageSummaryRequestObjectAsync()
        {
            // Snippet: SearchSparkApplicationExecutorStageSummaryAsync(SearchSparkApplicationExecutorStageSummaryRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSparkApplicationExecutorStageSummaryRequest request = new SearchSparkApplicationExecutorStageSummaryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = batchControllerClient.SearchSparkApplicationExecutorStageSummaryAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorStageSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorStageSummary> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorStageSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutorStageSummary</summary>
        public void SearchSparkApplicationExecutorStageSummary()
        {
            // Snippet: SearchSparkApplicationExecutorStageSummary(string, string, long, int, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = batchControllerClient.SearchSparkApplicationExecutorStageSummary(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorStageSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorStageSummary> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorStageSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutorStageSummaryAsync</summary>
        public async Task SearchSparkApplicationExecutorStageSummaryAsync()
        {
            // Snippet: SearchSparkApplicationExecutorStageSummaryAsync(string, string, long, int, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = batchControllerClient.SearchSparkApplicationExecutorStageSummaryAsync(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorStageSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorStageSummary> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorStageSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutorStageSummary</summary>
        public void SearchSparkApplicationExecutorStageSummaryResourceNames()
        {
            // Snippet: SearchSparkApplicationExecutorStageSummary(SparkApplicationName, BatchName, long, int, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = batchControllerClient.SearchSparkApplicationExecutorStageSummary(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorStageSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorStageSummary> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorStageSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationExecutorStageSummaryAsync</summary>
        public async Task SearchSparkApplicationExecutorStageSummaryResourceNamesAsync()
        {
            // Snippet: SearchSparkApplicationExecutorStageSummaryAsync(SparkApplicationName, BatchName, long, int, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = batchControllerClient.SearchSparkApplicationExecutorStageSummaryAsync(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (ExecutorStageSummary item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<ExecutorStageSummary> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (ExecutorStageSummary item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationSqlQueries</summary>
        public void SearchSparkApplicationSqlQueriesRequestObject()
        {
            // Snippet: SearchSparkApplicationSqlQueries(SearchSparkApplicationSqlQueriesRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SearchSparkApplicationSqlQueriesRequest request = new SearchSparkApplicationSqlQueriesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                Details = false,
                PlanDescription = false,
            };
            // Make the request
            PagedEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationSqlQueries(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SqlExecutionUiData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationSqlQueriesAsync</summary>
        public async Task SearchSparkApplicationSqlQueriesRequestObjectAsync()
        {
            // Snippet: SearchSparkApplicationSqlQueriesAsync(SearchSparkApplicationSqlQueriesRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSparkApplicationSqlQueriesRequest request = new SearchSparkApplicationSqlQueriesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                Details = false,
                PlanDescription = false,
            };
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationSqlQueriesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SqlExecutionUiData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationSqlQueries</summary>
        public void SearchSparkApplicationSqlQueries()
        {
            // Snippet: SearchSparkApplicationSqlQueries(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationSqlQueries(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SqlExecutionUiData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationSqlQueriesAsync</summary>
        public async Task SearchSparkApplicationSqlQueriesAsync()
        {
            // Snippet: SearchSparkApplicationSqlQueriesAsync(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationSqlQueriesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SqlExecutionUiData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationSqlQueries</summary>
        public void SearchSparkApplicationSqlQueriesResourceNames()
        {
            // Snippet: SearchSparkApplicationSqlQueries(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationSqlQueries(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SqlExecutionUiData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationSqlQueriesAsync</summary>
        public async Task SearchSparkApplicationSqlQueriesResourceNamesAsync()
        {
            // Snippet: SearchSparkApplicationSqlQueriesAsync(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationSqlQueriesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SqlExecutionUiData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlQuery</summary>
        public void AccessSparkApplicationSqlQueryRequestObject()
        {
            // Snippet: AccessSparkApplicationSqlQuery(AccessSparkApplicationSqlQueryRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            AccessSparkApplicationSqlQueryRequest request = new AccessSparkApplicationSqlQueryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                ExecutionId = 0L,
                Details = false,
                PlanDescription = false,
            };
            // Make the request
            AccessSparkApplicationSqlQueryResponse response = batchControllerClient.AccessSparkApplicationSqlQuery(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlQueryAsync</summary>
        public async Task AccessSparkApplicationSqlQueryRequestObjectAsync()
        {
            // Snippet: AccessSparkApplicationSqlQueryAsync(AccessSparkApplicationSqlQueryRequest, CallSettings)
            // Additional: AccessSparkApplicationSqlQueryAsync(AccessSparkApplicationSqlQueryRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSparkApplicationSqlQueryRequest request = new AccessSparkApplicationSqlQueryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                ExecutionId = 0L,
                Details = false,
                PlanDescription = false,
            };
            // Make the request
            AccessSparkApplicationSqlQueryResponse response = await batchControllerClient.AccessSparkApplicationSqlQueryAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlQuery</summary>
        public void AccessSparkApplicationSqlQuery()
        {
            // Snippet: AccessSparkApplicationSqlQuery(string, string, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationSqlQueryResponse response = batchControllerClient.AccessSparkApplicationSqlQuery(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlQueryAsync</summary>
        public async Task AccessSparkApplicationSqlQueryAsync()
        {
            // Snippet: AccessSparkApplicationSqlQueryAsync(string, string, long, CallSettings)
            // Additional: AccessSparkApplicationSqlQueryAsync(string, string, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationSqlQueryResponse response = await batchControllerClient.AccessSparkApplicationSqlQueryAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlQuery</summary>
        public void AccessSparkApplicationSqlQueryResourceNames()
        {
            // Snippet: AccessSparkApplicationSqlQuery(SparkApplicationName, BatchName, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationSqlQueryResponse response = batchControllerClient.AccessSparkApplicationSqlQuery(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlQueryAsync</summary>
        public async Task AccessSparkApplicationSqlQueryResourceNamesAsync()
        {
            // Snippet: AccessSparkApplicationSqlQueryAsync(SparkApplicationName, BatchName, long, CallSettings)
            // Additional: AccessSparkApplicationSqlQueryAsync(SparkApplicationName, BatchName, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationSqlQueryResponse response = await batchControllerClient.AccessSparkApplicationSqlQueryAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlSparkPlanGraph</summary>
        public void AccessSparkApplicationSqlSparkPlanGraphRequestObject()
        {
            // Snippet: AccessSparkApplicationSqlSparkPlanGraph(AccessSparkApplicationSqlSparkPlanGraphRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            AccessSparkApplicationSqlSparkPlanGraphRequest request = new AccessSparkApplicationSqlSparkPlanGraphRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                ExecutionId = 0L,
            };
            // Make the request
            AccessSparkApplicationSqlSparkPlanGraphResponse response = batchControllerClient.AccessSparkApplicationSqlSparkPlanGraph(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlSparkPlanGraphAsync</summary>
        public async Task AccessSparkApplicationSqlSparkPlanGraphRequestObjectAsync()
        {
            // Snippet: AccessSparkApplicationSqlSparkPlanGraphAsync(AccessSparkApplicationSqlSparkPlanGraphRequest, CallSettings)
            // Additional: AccessSparkApplicationSqlSparkPlanGraphAsync(AccessSparkApplicationSqlSparkPlanGraphRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSparkApplicationSqlSparkPlanGraphRequest request = new AccessSparkApplicationSqlSparkPlanGraphRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                ExecutionId = 0L,
            };
            // Make the request
            AccessSparkApplicationSqlSparkPlanGraphResponse response = await batchControllerClient.AccessSparkApplicationSqlSparkPlanGraphAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlSparkPlanGraph</summary>
        public void AccessSparkApplicationSqlSparkPlanGraph()
        {
            // Snippet: AccessSparkApplicationSqlSparkPlanGraph(string, string, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationSqlSparkPlanGraphResponse response = batchControllerClient.AccessSparkApplicationSqlSparkPlanGraph(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlSparkPlanGraphAsync</summary>
        public async Task AccessSparkApplicationSqlSparkPlanGraphAsync()
        {
            // Snippet: AccessSparkApplicationSqlSparkPlanGraphAsync(string, string, long, CallSettings)
            // Additional: AccessSparkApplicationSqlSparkPlanGraphAsync(string, string, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationSqlSparkPlanGraphResponse response = await batchControllerClient.AccessSparkApplicationSqlSparkPlanGraphAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlSparkPlanGraph</summary>
        public void AccessSparkApplicationSqlSparkPlanGraphResourceNames()
        {
            // Snippet: AccessSparkApplicationSqlSparkPlanGraph(SparkApplicationName, BatchName, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationSqlSparkPlanGraphResponse response = batchControllerClient.AccessSparkApplicationSqlSparkPlanGraph(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationSqlSparkPlanGraphAsync</summary>
        public async Task AccessSparkApplicationSqlSparkPlanGraphResourceNamesAsync()
        {
            // Snippet: AccessSparkApplicationSqlSparkPlanGraphAsync(SparkApplicationName, BatchName, long, CallSettings)
            // Additional: AccessSparkApplicationSqlSparkPlanGraphAsync(SparkApplicationName, BatchName, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationSqlSparkPlanGraphResponse response = await batchControllerClient.AccessSparkApplicationSqlSparkPlanGraphAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageRddOperationGraph</summary>
        public void AccessSparkApplicationStageRddOperationGraphRequestObject()
        {
            // Snippet: AccessSparkApplicationStageRddOperationGraph(AccessSparkApplicationStageRddOperationGraphRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            AccessSparkApplicationStageRddOperationGraphRequest request = new AccessSparkApplicationStageRddOperationGraphRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
            };
            // Make the request
            AccessSparkApplicationStageRddOperationGraphResponse response = batchControllerClient.AccessSparkApplicationStageRddOperationGraph(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageRddOperationGraphAsync</summary>
        public async Task AccessSparkApplicationStageRddOperationGraphRequestObjectAsync()
        {
            // Snippet: AccessSparkApplicationStageRddOperationGraphAsync(AccessSparkApplicationStageRddOperationGraphRequest, CallSettings)
            // Additional: AccessSparkApplicationStageRddOperationGraphAsync(AccessSparkApplicationStageRddOperationGraphRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSparkApplicationStageRddOperationGraphRequest request = new AccessSparkApplicationStageRddOperationGraphRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
            };
            // Make the request
            AccessSparkApplicationStageRddOperationGraphResponse response = await batchControllerClient.AccessSparkApplicationStageRddOperationGraphAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageRddOperationGraph</summary>
        public void AccessSparkApplicationStageRddOperationGraph()
        {
            // Snippet: AccessSparkApplicationStageRddOperationGraph(string, string, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            // Make the request
            AccessSparkApplicationStageRddOperationGraphResponse response = batchControllerClient.AccessSparkApplicationStageRddOperationGraph(name, parent, stageId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageRddOperationGraphAsync</summary>
        public async Task AccessSparkApplicationStageRddOperationGraphAsync()
        {
            // Snippet: AccessSparkApplicationStageRddOperationGraphAsync(string, string, long, CallSettings)
            // Additional: AccessSparkApplicationStageRddOperationGraphAsync(string, string, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            // Make the request
            AccessSparkApplicationStageRddOperationGraphResponse response = await batchControllerClient.AccessSparkApplicationStageRddOperationGraphAsync(name, parent, stageId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageRddOperationGraph</summary>
        public void AccessSparkApplicationStageRddOperationGraphResourceNames()
        {
            // Snippet: AccessSparkApplicationStageRddOperationGraph(SparkApplicationName, BatchName, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            // Make the request
            AccessSparkApplicationStageRddOperationGraphResponse response = batchControllerClient.AccessSparkApplicationStageRddOperationGraph(name, parent, stageId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationStageRddOperationGraphAsync</summary>
        public async Task AccessSparkApplicationStageRddOperationGraphResourceNamesAsync()
        {
            // Snippet: AccessSparkApplicationStageRddOperationGraphAsync(SparkApplicationName, BatchName, long, CallSettings)
            // Additional: AccessSparkApplicationStageRddOperationGraphAsync(SparkApplicationName, BatchName, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            // Make the request
            AccessSparkApplicationStageRddOperationGraphResponse response = await batchControllerClient.AccessSparkApplicationStageRddOperationGraphAsync(name, parent, stageId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationEnvironmentInfo</summary>
        public void AccessSparkApplicationEnvironmentInfoRequestObject()
        {
            // Snippet: AccessSparkApplicationEnvironmentInfo(AccessSparkApplicationEnvironmentInfoRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            AccessSparkApplicationEnvironmentInfoRequest request = new AccessSparkApplicationEnvironmentInfoRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            AccessSparkApplicationEnvironmentInfoResponse response = batchControllerClient.AccessSparkApplicationEnvironmentInfo(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationEnvironmentInfoAsync</summary>
        public async Task AccessSparkApplicationEnvironmentInfoRequestObjectAsync()
        {
            // Snippet: AccessSparkApplicationEnvironmentInfoAsync(AccessSparkApplicationEnvironmentInfoRequest, CallSettings)
            // Additional: AccessSparkApplicationEnvironmentInfoAsync(AccessSparkApplicationEnvironmentInfoRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSparkApplicationEnvironmentInfoRequest request = new AccessSparkApplicationEnvironmentInfoRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            AccessSparkApplicationEnvironmentInfoResponse response = await batchControllerClient.AccessSparkApplicationEnvironmentInfoAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationEnvironmentInfo</summary>
        public void AccessSparkApplicationEnvironmentInfo()
        {
            // Snippet: AccessSparkApplicationEnvironmentInfo(string, string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            AccessSparkApplicationEnvironmentInfoResponse response = batchControllerClient.AccessSparkApplicationEnvironmentInfo(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationEnvironmentInfoAsync</summary>
        public async Task AccessSparkApplicationEnvironmentInfoAsync()
        {
            // Snippet: AccessSparkApplicationEnvironmentInfoAsync(string, string, CallSettings)
            // Additional: AccessSparkApplicationEnvironmentInfoAsync(string, string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            AccessSparkApplicationEnvironmentInfoResponse response = await batchControllerClient.AccessSparkApplicationEnvironmentInfoAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationEnvironmentInfo</summary>
        public void AccessSparkApplicationEnvironmentInfoResourceNames()
        {
            // Snippet: AccessSparkApplicationEnvironmentInfo(SparkApplicationName, BatchName, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            AccessSparkApplicationEnvironmentInfoResponse response = batchControllerClient.AccessSparkApplicationEnvironmentInfo(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationEnvironmentInfoAsync</summary>
        public async Task AccessSparkApplicationEnvironmentInfoResourceNamesAsync()
        {
            // Snippet: AccessSparkApplicationEnvironmentInfoAsync(SparkApplicationName, BatchName, CallSettings)
            // Additional: AccessSparkApplicationEnvironmentInfoAsync(SparkApplicationName, BatchName, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            AccessSparkApplicationEnvironmentInfoResponse response = await batchControllerClient.AccessSparkApplicationEnvironmentInfoAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationJobs</summary>
        public void SummarizeSparkApplicationJobsRequestObject()
        {
            // Snippet: SummarizeSparkApplicationJobs(SummarizeSparkApplicationJobsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SummarizeSparkApplicationJobsRequest request = new SummarizeSparkApplicationJobsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            SummarizeSparkApplicationJobsResponse response = batchControllerClient.SummarizeSparkApplicationJobs(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationJobsAsync</summary>
        public async Task SummarizeSparkApplicationJobsRequestObjectAsync()
        {
            // Snippet: SummarizeSparkApplicationJobsAsync(SummarizeSparkApplicationJobsRequest, CallSettings)
            // Additional: SummarizeSparkApplicationJobsAsync(SummarizeSparkApplicationJobsRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SummarizeSparkApplicationJobsRequest request = new SummarizeSparkApplicationJobsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            SummarizeSparkApplicationJobsResponse response = await batchControllerClient.SummarizeSparkApplicationJobsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationJobs</summary>
        public void SummarizeSparkApplicationJobs()
        {
            // Snippet: SummarizeSparkApplicationJobs(string, string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            SummarizeSparkApplicationJobsResponse response = batchControllerClient.SummarizeSparkApplicationJobs(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationJobsAsync</summary>
        public async Task SummarizeSparkApplicationJobsAsync()
        {
            // Snippet: SummarizeSparkApplicationJobsAsync(string, string, CallSettings)
            // Additional: SummarizeSparkApplicationJobsAsync(string, string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            SummarizeSparkApplicationJobsResponse response = await batchControllerClient.SummarizeSparkApplicationJobsAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationJobs</summary>
        public void SummarizeSparkApplicationJobsResourceNames()
        {
            // Snippet: SummarizeSparkApplicationJobs(SparkApplicationName, BatchName, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            SummarizeSparkApplicationJobsResponse response = batchControllerClient.SummarizeSparkApplicationJobs(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationJobsAsync</summary>
        public async Task SummarizeSparkApplicationJobsResourceNamesAsync()
        {
            // Snippet: SummarizeSparkApplicationJobsAsync(SparkApplicationName, BatchName, CallSettings)
            // Additional: SummarizeSparkApplicationJobsAsync(SparkApplicationName, BatchName, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            SummarizeSparkApplicationJobsResponse response = await batchControllerClient.SummarizeSparkApplicationJobsAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStages</summary>
        public void SummarizeSparkApplicationStagesRequestObject()
        {
            // Snippet: SummarizeSparkApplicationStages(SummarizeSparkApplicationStagesRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SummarizeSparkApplicationStagesRequest request = new SummarizeSparkApplicationStagesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            SummarizeSparkApplicationStagesResponse response = batchControllerClient.SummarizeSparkApplicationStages(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStagesAsync</summary>
        public async Task SummarizeSparkApplicationStagesRequestObjectAsync()
        {
            // Snippet: SummarizeSparkApplicationStagesAsync(SummarizeSparkApplicationStagesRequest, CallSettings)
            // Additional: SummarizeSparkApplicationStagesAsync(SummarizeSparkApplicationStagesRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SummarizeSparkApplicationStagesRequest request = new SummarizeSparkApplicationStagesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            SummarizeSparkApplicationStagesResponse response = await batchControllerClient.SummarizeSparkApplicationStagesAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStages</summary>
        public void SummarizeSparkApplicationStages()
        {
            // Snippet: SummarizeSparkApplicationStages(string, string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            SummarizeSparkApplicationStagesResponse response = batchControllerClient.SummarizeSparkApplicationStages(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStagesAsync</summary>
        public async Task SummarizeSparkApplicationStagesAsync()
        {
            // Snippet: SummarizeSparkApplicationStagesAsync(string, string, CallSettings)
            // Additional: SummarizeSparkApplicationStagesAsync(string, string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            SummarizeSparkApplicationStagesResponse response = await batchControllerClient.SummarizeSparkApplicationStagesAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStages</summary>
        public void SummarizeSparkApplicationStagesResourceNames()
        {
            // Snippet: SummarizeSparkApplicationStages(SparkApplicationName, BatchName, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            SummarizeSparkApplicationStagesResponse response = batchControllerClient.SummarizeSparkApplicationStages(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStagesAsync</summary>
        public async Task SummarizeSparkApplicationStagesResourceNamesAsync()
        {
            // Snippet: SummarizeSparkApplicationStagesAsync(SparkApplicationName, BatchName, CallSettings)
            // Additional: SummarizeSparkApplicationStagesAsync(SparkApplicationName, BatchName, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            SummarizeSparkApplicationStagesResponse response = await batchControllerClient.SummarizeSparkApplicationStagesAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStageAttemptTasks</summary>
        public void SummarizeSparkApplicationStageAttemptTasksRequestObject()
        {
            // Snippet: SummarizeSparkApplicationStageAttemptTasks(SummarizeSparkApplicationStageAttemptTasksRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SummarizeSparkApplicationStageAttemptTasksRequest request = new SummarizeSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            SummarizeSparkApplicationStageAttemptTasksResponse response = batchControllerClient.SummarizeSparkApplicationStageAttemptTasks(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SummarizeSparkApplicationStageAttemptTasksRequestObjectAsync()
        {
            // Snippet: SummarizeSparkApplicationStageAttemptTasksAsync(SummarizeSparkApplicationStageAttemptTasksRequest, CallSettings)
            // Additional: SummarizeSparkApplicationStageAttemptTasksAsync(SummarizeSparkApplicationStageAttemptTasksRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SummarizeSparkApplicationStageAttemptTasksRequest request = new SummarizeSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            SummarizeSparkApplicationStageAttemptTasksResponse response = await batchControllerClient.SummarizeSparkApplicationStageAttemptTasksAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStageAttemptTasks</summary>
        public void SummarizeSparkApplicationStageAttemptTasks()
        {
            // Snippet: SummarizeSparkApplicationStageAttemptTasks(string, string, long, int, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            SummarizeSparkApplicationStageAttemptTasksResponse response = batchControllerClient.SummarizeSparkApplicationStageAttemptTasks(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SummarizeSparkApplicationStageAttemptTasksAsync()
        {
            // Snippet: SummarizeSparkApplicationStageAttemptTasksAsync(string, string, long, int, CallSettings)
            // Additional: SummarizeSparkApplicationStageAttemptTasksAsync(string, string, long, int, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            SummarizeSparkApplicationStageAttemptTasksResponse response = await batchControllerClient.SummarizeSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStageAttemptTasks</summary>
        public void SummarizeSparkApplicationStageAttemptTasksResourceNames()
        {
            // Snippet: SummarizeSparkApplicationStageAttemptTasks(SparkApplicationName, BatchName, long, int, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            SummarizeSparkApplicationStageAttemptTasksResponse response = batchControllerClient.SummarizeSparkApplicationStageAttemptTasks(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SummarizeSparkApplicationStageAttemptTasksResourceNamesAsync()
        {
            // Snippet: SummarizeSparkApplicationStageAttemptTasksAsync(SparkApplicationName, BatchName, long, int, CallSettings)
            // Additional: SummarizeSparkApplicationStageAttemptTasksAsync(SparkApplicationName, BatchName, long, int, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            SummarizeSparkApplicationStageAttemptTasksResponse response = await batchControllerClient.SummarizeSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationExecutors</summary>
        public void SummarizeSparkApplicationExecutorsRequestObject()
        {
            // Snippet: SummarizeSparkApplicationExecutors(SummarizeSparkApplicationExecutorsRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SummarizeSparkApplicationExecutorsRequest request = new SummarizeSparkApplicationExecutorsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            SummarizeSparkApplicationExecutorsResponse response = batchControllerClient.SummarizeSparkApplicationExecutors(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationExecutorsAsync</summary>
        public async Task SummarizeSparkApplicationExecutorsRequestObjectAsync()
        {
            // Snippet: SummarizeSparkApplicationExecutorsAsync(SummarizeSparkApplicationExecutorsRequest, CallSettings)
            // Additional: SummarizeSparkApplicationExecutorsAsync(SummarizeSparkApplicationExecutorsRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SummarizeSparkApplicationExecutorsRequest request = new SummarizeSparkApplicationExecutorsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            SummarizeSparkApplicationExecutorsResponse response = await batchControllerClient.SummarizeSparkApplicationExecutorsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationExecutors</summary>
        public void SummarizeSparkApplicationExecutors()
        {
            // Snippet: SummarizeSparkApplicationExecutors(string, string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            SummarizeSparkApplicationExecutorsResponse response = batchControllerClient.SummarizeSparkApplicationExecutors(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationExecutorsAsync</summary>
        public async Task SummarizeSparkApplicationExecutorsAsync()
        {
            // Snippet: SummarizeSparkApplicationExecutorsAsync(string, string, CallSettings)
            // Additional: SummarizeSparkApplicationExecutorsAsync(string, string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            SummarizeSparkApplicationExecutorsResponse response = await batchControllerClient.SummarizeSparkApplicationExecutorsAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationExecutors</summary>
        public void SummarizeSparkApplicationExecutorsResourceNames()
        {
            // Snippet: SummarizeSparkApplicationExecutors(SparkApplicationName, BatchName, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            SummarizeSparkApplicationExecutorsResponse response = batchControllerClient.SummarizeSparkApplicationExecutors(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSparkApplicationExecutorsAsync</summary>
        public async Task SummarizeSparkApplicationExecutorsResourceNamesAsync()
        {
            // Snippet: SummarizeSparkApplicationExecutorsAsync(SparkApplicationName, BatchName, CallSettings)
            // Additional: SummarizeSparkApplicationExecutorsAsync(SparkApplicationName, BatchName, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            SummarizeSparkApplicationExecutorsResponse response = await batchControllerClient.SummarizeSparkApplicationExecutorsAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationNativeSqlQueries</summary>
        public void SearchSparkApplicationNativeSqlQueriesRequestObject()
        {
            // Snippet: SearchSparkApplicationNativeSqlQueries(SearchSparkApplicationNativeSqlQueriesRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SearchSparkApplicationNativeSqlQueriesRequest request = new SearchSparkApplicationNativeSqlQueriesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            PagedEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationNativeSqlQueries(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (NativeSqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<NativeSqlExecutionUiData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (NativeSqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationNativeSqlQueriesAsync</summary>
        public async Task SearchSparkApplicationNativeSqlQueriesRequestObjectAsync()
        {
            // Snippet: SearchSparkApplicationNativeSqlQueriesAsync(SearchSparkApplicationNativeSqlQueriesRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSparkApplicationNativeSqlQueriesRequest request = new SearchSparkApplicationNativeSqlQueriesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationNativeSqlQueriesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (NativeSqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<NativeSqlExecutionUiData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (NativeSqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationNativeSqlQueries</summary>
        public void SearchSparkApplicationNativeSqlQueries()
        {
            // Snippet: SearchSparkApplicationNativeSqlQueries(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationNativeSqlQueries(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (NativeSqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<NativeSqlExecutionUiData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (NativeSqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationNativeSqlQueriesAsync</summary>
        public async Task SearchSparkApplicationNativeSqlQueriesAsync()
        {
            // Snippet: SearchSparkApplicationNativeSqlQueriesAsync(string, string, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationNativeSqlQueriesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (NativeSqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<NativeSqlExecutionUiData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (NativeSqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationNativeSqlQueries</summary>
        public void SearchSparkApplicationNativeSqlQueriesResourceNames()
        {
            // Snippet: SearchSparkApplicationNativeSqlQueries(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationNativeSqlQueries(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (NativeSqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<NativeSqlExecutionUiData> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (NativeSqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for SearchSparkApplicationNativeSqlQueriesAsync</summary>
        public async Task SearchSparkApplicationNativeSqlQueriesResourceNamesAsync()
        {
            // Snippet: SearchSparkApplicationNativeSqlQueriesAsync(SparkApplicationName, BatchName, string, int?, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            PagedAsyncEnumerable<SearchSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = batchControllerClient.SearchSparkApplicationNativeSqlQueriesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (NativeSqlExecutionUiData item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<NativeSqlExecutionUiData> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (NativeSqlExecutionUiData item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeSqlQuery</summary>
        public void AccessSparkApplicationNativeSqlQueryRequestObject()
        {
            // Snippet: AccessSparkApplicationNativeSqlQuery(AccessSparkApplicationNativeSqlQueryRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            AccessSparkApplicationNativeSqlQueryRequest request = new AccessSparkApplicationNativeSqlQueryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                ExecutionId = 0L,
            };
            // Make the request
            AccessSparkApplicationNativeSqlQueryResponse response = batchControllerClient.AccessSparkApplicationNativeSqlQuery(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeSqlQueryAsync</summary>
        public async Task AccessSparkApplicationNativeSqlQueryRequestObjectAsync()
        {
            // Snippet: AccessSparkApplicationNativeSqlQueryAsync(AccessSparkApplicationNativeSqlQueryRequest, CallSettings)
            // Additional: AccessSparkApplicationNativeSqlQueryAsync(AccessSparkApplicationNativeSqlQueryRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSparkApplicationNativeSqlQueryRequest request = new AccessSparkApplicationNativeSqlQueryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
                ExecutionId = 0L,
            };
            // Make the request
            AccessSparkApplicationNativeSqlQueryResponse response = await batchControllerClient.AccessSparkApplicationNativeSqlQueryAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeSqlQuery</summary>
        public void AccessSparkApplicationNativeSqlQuery()
        {
            // Snippet: AccessSparkApplicationNativeSqlQuery(string, string, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationNativeSqlQueryResponse response = batchControllerClient.AccessSparkApplicationNativeSqlQuery(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeSqlQueryAsync</summary>
        public async Task AccessSparkApplicationNativeSqlQueryAsync()
        {
            // Snippet: AccessSparkApplicationNativeSqlQueryAsync(string, string, long, CallSettings)
            // Additional: AccessSparkApplicationNativeSqlQueryAsync(string, string, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationNativeSqlQueryResponse response = await batchControllerClient.AccessSparkApplicationNativeSqlQueryAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeSqlQuery</summary>
        public void AccessSparkApplicationNativeSqlQueryResourceNames()
        {
            // Snippet: AccessSparkApplicationNativeSqlQuery(SparkApplicationName, BatchName, long, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationNativeSqlQueryResponse response = batchControllerClient.AccessSparkApplicationNativeSqlQuery(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeSqlQueryAsync</summary>
        public async Task AccessSparkApplicationNativeSqlQueryResourceNamesAsync()
        {
            // Snippet: AccessSparkApplicationNativeSqlQueryAsync(SparkApplicationName, BatchName, long, CallSettings)
            // Additional: AccessSparkApplicationNativeSqlQueryAsync(SparkApplicationName, BatchName, long, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            long executionId = 0L;
            // Make the request
            AccessSparkApplicationNativeSqlQueryResponse response = await batchControllerClient.AccessSparkApplicationNativeSqlQueryAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeBuildInfo</summary>
        public void AccessSparkApplicationNativeBuildInfoRequestObject()
        {
            // Snippet: AccessSparkApplicationNativeBuildInfo(AccessSparkApplicationNativeBuildInfoRequest, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            AccessSparkApplicationNativeBuildInfoRequest request = new AccessSparkApplicationNativeBuildInfoRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            AccessSparkApplicationNativeBuildInfoResponse response = batchControllerClient.AccessSparkApplicationNativeBuildInfo(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeBuildInfoAsync</summary>
        public async Task AccessSparkApplicationNativeBuildInfoRequestObjectAsync()
        {
            // Snippet: AccessSparkApplicationNativeBuildInfoAsync(AccessSparkApplicationNativeBuildInfoRequest, CallSettings)
            // Additional: AccessSparkApplicationNativeBuildInfoAsync(AccessSparkApplicationNativeBuildInfoRequest, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSparkApplicationNativeBuildInfoRequest request = new AccessSparkApplicationNativeBuildInfoRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsBatchName = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]"),
            };
            // Make the request
            AccessSparkApplicationNativeBuildInfoResponse response = await batchControllerClient.AccessSparkApplicationNativeBuildInfoAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeBuildInfo</summary>
        public void AccessSparkApplicationNativeBuildInfo()
        {
            // Snippet: AccessSparkApplicationNativeBuildInfo(string, string, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            AccessSparkApplicationNativeBuildInfoResponse response = batchControllerClient.AccessSparkApplicationNativeBuildInfo(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeBuildInfoAsync</summary>
        public async Task AccessSparkApplicationNativeBuildInfoAsync()
        {
            // Snippet: AccessSparkApplicationNativeBuildInfoAsync(string, string, CallSettings)
            // Additional: AccessSparkApplicationNativeBuildInfoAsync(string, string, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]";
            // Make the request
            AccessSparkApplicationNativeBuildInfoResponse response = await batchControllerClient.AccessSparkApplicationNativeBuildInfoAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeBuildInfo</summary>
        public void AccessSparkApplicationNativeBuildInfoResourceNames()
        {
            // Snippet: AccessSparkApplicationNativeBuildInfo(SparkApplicationName, BatchName, CallSettings)
            // Create client
            BatchControllerClient batchControllerClient = BatchControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            AccessSparkApplicationNativeBuildInfoResponse response = batchControllerClient.AccessSparkApplicationNativeBuildInfo(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSparkApplicationNativeBuildInfoAsync</summary>
        public async Task AccessSparkApplicationNativeBuildInfoResourceNamesAsync()
        {
            // Snippet: AccessSparkApplicationNativeBuildInfoAsync(SparkApplicationName, BatchName, CallSettings)
            // Additional: AccessSparkApplicationNativeBuildInfoAsync(SparkApplicationName, BatchName, CancellationToken)
            // Create client
            BatchControllerClient batchControllerClient = await BatchControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            BatchName parent = BatchName.FromProjectLocationBatch("[PROJECT]", "[LOCATION]", "[BATCH]");
            // Make the request
            AccessSparkApplicationNativeBuildInfoResponse response = await batchControllerClient.AccessSparkApplicationNativeBuildInfoAsync(name, parent);
            // End snippet
        }
    }
}
