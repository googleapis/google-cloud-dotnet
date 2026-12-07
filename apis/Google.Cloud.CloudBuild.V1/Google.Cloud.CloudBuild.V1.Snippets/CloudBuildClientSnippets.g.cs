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
    using Google.Api;
    using Google.Api.Gax;
    using Google.Api.Gax.ResourceNames;
    using Google.Cloud.CloudBuild.V1;
    using Google.LongRunning;
    using Google.Protobuf.WellKnownTypes;
    using System;
    using System.Threading.Tasks;

    /// <summary>Generated snippets.</summary>
    public sealed class AllGeneratedCloudBuildClientSnippets
    {
        /// <summary>Snippet for CreateBuild</summary>
        public void CreateBuildRequestObject()
        {
            // Snippet: CreateBuild(CreateBuildRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            CreateBuildRequest request = new CreateBuildRequest
            {
                ProjectId = "",
                Build = new Build(),
                ParentAsProjectName = ProjectName.FromProject("[PROJECT]"),
            };
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.CreateBuild(request);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuildAsync</summary>
        public async Task CreateBuildRequestObjectAsync()
        {
            // Snippet: CreateBuildAsync(CreateBuildRequest, CallSettings)
            // Additional: CreateBuildAsync(CreateBuildRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            CreateBuildRequest request = new CreateBuildRequest
            {
                ProjectId = "",
                Build = new Build(),
                ParentAsProjectName = ProjectName.FromProject("[PROJECT]"),
            };
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.CreateBuildAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuild</summary>
        public void CreateBuild1()
        {
            // Snippet: CreateBuild(string, Build, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            Build build = new Build();
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.CreateBuild(projectId, build);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuildAsync</summary>
        public async Task CreateBuild1Async()
        {
            // Snippet: CreateBuildAsync(string, Build, CallSettings)
            // Additional: CreateBuildAsync(string, Build, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            Build build = new Build();
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.CreateBuildAsync(projectId, build);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuild</summary>
        public void CreateBuild2()
        {
            // Snippet: CreateBuild(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]";
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.CreateBuild(parent);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuildAsync</summary>
        public async Task CreateBuild2Async()
        {
            // Snippet: CreateBuildAsync(string, CallSettings)
            // Additional: CreateBuildAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]";
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.CreateBuildAsync(parent);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuild</summary>
        public void CreateBuild2ResourceNames1()
        {
            // Snippet: CreateBuild(ProjectName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ProjectName parent = ProjectName.FromProject("[PROJECT]");
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.CreateBuild(parent);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuildAsync</summary>
        public async Task CreateBuild2ResourceNames1Async()
        {
            // Snippet: CreateBuildAsync(ProjectName, CallSettings)
            // Additional: CreateBuildAsync(ProjectName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ProjectName parent = ProjectName.FromProject("[PROJECT]");
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.CreateBuildAsync(parent);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuild</summary>
        public void CreateBuild2ResourceNames2()
        {
            // Snippet: CreateBuild(LocationName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.CreateBuild(parent);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuildAsync</summary>
        public async Task CreateBuild2ResourceNames2Async()
        {
            // Snippet: CreateBuildAsync(LocationName, CallSettings)
            // Additional: CreateBuildAsync(LocationName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.CreateBuildAsync(parent);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for GetBuild</summary>
        public void GetBuildRequestObject()
        {
            // Snippet: GetBuild(GetBuildRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            GetBuildRequest request = new GetBuildRequest
            {
                ProjectId = "",
                Id = "",
                BuildName = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]"),
            };
            // Make the request
            Build response = cloudBuildClient.GetBuild(request);
            // End snippet
        }

        /// <summary>Snippet for GetBuildAsync</summary>
        public async Task GetBuildRequestObjectAsync()
        {
            // Snippet: GetBuildAsync(GetBuildRequest, CallSettings)
            // Additional: GetBuildAsync(GetBuildRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            GetBuildRequest request = new GetBuildRequest
            {
                ProjectId = "",
                Id = "",
                BuildName = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]"),
            };
            // Make the request
            Build response = await cloudBuildClient.GetBuildAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetBuild</summary>
        public void GetBuild1()
        {
            // Snippet: GetBuild(string, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            string id = "";
            // Make the request
            Build response = cloudBuildClient.GetBuild(projectId, id);
            // End snippet
        }

        /// <summary>Snippet for GetBuildAsync</summary>
        public async Task GetBuild1Async()
        {
            // Snippet: GetBuildAsync(string, string, CallSettings)
            // Additional: GetBuildAsync(string, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            string id = "";
            // Make the request
            Build response = await cloudBuildClient.GetBuildAsync(projectId, id);
            // End snippet
        }

        /// <summary>Snippet for GetBuild</summary>
        public void GetBuild2()
        {
            // Snippet: GetBuild(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/builds/[BUILD]";
            // Make the request
            Build response = cloudBuildClient.GetBuild(name);
            // End snippet
        }

        /// <summary>Snippet for GetBuildAsync</summary>
        public async Task GetBuild2Async()
        {
            // Snippet: GetBuildAsync(string, CallSettings)
            // Additional: GetBuildAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/builds/[BUILD]";
            // Make the request
            Build response = await cloudBuildClient.GetBuildAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetBuild</summary>
        public void GetBuild2ResourceNames()
        {
            // Snippet: GetBuild(BuildName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BuildName name = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]");
            // Make the request
            Build response = cloudBuildClient.GetBuild(name);
            // End snippet
        }

        /// <summary>Snippet for GetBuildAsync</summary>
        public async Task GetBuild2ResourceNamesAsync()
        {
            // Snippet: GetBuildAsync(BuildName, CallSettings)
            // Additional: GetBuildAsync(BuildName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BuildName name = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]");
            // Make the request
            Build response = await cloudBuildClient.GetBuildAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListBuilds</summary>
        public void ListBuildsRequestObject()
        {
            // Snippet: ListBuilds(ListBuildsRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ListBuildsRequest request = new ListBuildsRequest
            {
                ProjectId = "",
                Filter = "",
                ParentAsProjectName = ProjectName.FromProject("[PROJECT]"),
            };
            // Make the request
            PagedEnumerable<ListBuildsResponse, Build> response = cloudBuildClient.ListBuilds(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Build item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBuildsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Build item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Build> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Build item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBuildsAsync</summary>
        public async Task ListBuildsRequestObjectAsync()
        {
            // Snippet: ListBuildsAsync(ListBuildsRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ListBuildsRequest request = new ListBuildsRequest
            {
                ProjectId = "",
                Filter = "",
                ParentAsProjectName = ProjectName.FromProject("[PROJECT]"),
            };
            // Make the request
            PagedAsyncEnumerable<ListBuildsResponse, Build> response = cloudBuildClient.ListBuildsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Build item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBuildsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Build item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Build> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Build item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBuilds</summary>
        public void ListBuilds()
        {
            // Snippet: ListBuilds(string, string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            string filter = "";
            // Make the request
            PagedEnumerable<ListBuildsResponse, Build> response = cloudBuildClient.ListBuilds(projectId, filter);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Build item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBuildsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Build item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Build> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Build item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBuildsAsync</summary>
        public async Task ListBuildsAsync()
        {
            // Snippet: ListBuildsAsync(string, string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            string filter = "";
            // Make the request
            PagedAsyncEnumerable<ListBuildsResponse, Build> response = cloudBuildClient.ListBuildsAsync(projectId, filter);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Build item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBuildsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Build item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Build> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Build item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for CancelBuild</summary>
        public void CancelBuildRequestObject()
        {
            // Snippet: CancelBuild(CancelBuildRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            CancelBuildRequest request = new CancelBuildRequest
            {
                ProjectId = "",
                Id = "",
                BuildName = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]"),
            };
            // Make the request
            Build response = cloudBuildClient.CancelBuild(request);
            // End snippet
        }

        /// <summary>Snippet for CancelBuildAsync</summary>
        public async Task CancelBuildRequestObjectAsync()
        {
            // Snippet: CancelBuildAsync(CancelBuildRequest, CallSettings)
            // Additional: CancelBuildAsync(CancelBuildRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            CancelBuildRequest request = new CancelBuildRequest
            {
                ProjectId = "",
                Id = "",
                BuildName = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]"),
            };
            // Make the request
            Build response = await cloudBuildClient.CancelBuildAsync(request);
            // End snippet
        }

        /// <summary>Snippet for CancelBuild</summary>
        public void CancelBuild1()
        {
            // Snippet: CancelBuild(string, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            string id = "";
            // Make the request
            Build response = cloudBuildClient.CancelBuild(projectId, id);
            // End snippet
        }

        /// <summary>Snippet for CancelBuildAsync</summary>
        public async Task CancelBuild1Async()
        {
            // Snippet: CancelBuildAsync(string, string, CallSettings)
            // Additional: CancelBuildAsync(string, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            string id = "";
            // Make the request
            Build response = await cloudBuildClient.CancelBuildAsync(projectId, id);
            // End snippet
        }

        /// <summary>Snippet for CancelBuild</summary>
        public void CancelBuild2()
        {
            // Snippet: CancelBuild(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/builds/[BUILD]";
            // Make the request
            Build response = cloudBuildClient.CancelBuild(name);
            // End snippet
        }

        /// <summary>Snippet for CancelBuildAsync</summary>
        public async Task CancelBuild2Async()
        {
            // Snippet: CancelBuildAsync(string, CallSettings)
            // Additional: CancelBuildAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/builds/[BUILD]";
            // Make the request
            Build response = await cloudBuildClient.CancelBuildAsync(name);
            // End snippet
        }

        /// <summary>Snippet for CancelBuild</summary>
        public void CancelBuild2ResourceNames()
        {
            // Snippet: CancelBuild(BuildName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BuildName name = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]");
            // Make the request
            Build response = cloudBuildClient.CancelBuild(name);
            // End snippet
        }

        /// <summary>Snippet for CancelBuildAsync</summary>
        public async Task CancelBuild2ResourceNamesAsync()
        {
            // Snippet: CancelBuildAsync(BuildName, CallSettings)
            // Additional: CancelBuildAsync(BuildName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BuildName name = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]");
            // Make the request
            Build response = await cloudBuildClient.CancelBuildAsync(name);
            // End snippet
        }

        /// <summary>Snippet for RetryBuild</summary>
        public void RetryBuildRequestObject()
        {
            // Snippet: RetryBuild(RetryBuildRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            RetryBuildRequest request = new RetryBuildRequest
            {
                ProjectId = "",
                Id = "",
                BuildName = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]"),
            };
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.RetryBuild(request);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceRetryBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RetryBuildAsync</summary>
        public async Task RetryBuildRequestObjectAsync()
        {
            // Snippet: RetryBuildAsync(RetryBuildRequest, CallSettings)
            // Additional: RetryBuildAsync(RetryBuildRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            RetryBuildRequest request = new RetryBuildRequest
            {
                ProjectId = "",
                Id = "",
                BuildName = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]"),
            };
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.RetryBuildAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceRetryBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RetryBuild</summary>
        public void RetryBuild1()
        {
            // Snippet: RetryBuild(string, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            string id = "";
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.RetryBuild(projectId, id);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceRetryBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RetryBuildAsync</summary>
        public async Task RetryBuild1Async()
        {
            // Snippet: RetryBuildAsync(string, string, CallSettings)
            // Additional: RetryBuildAsync(string, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            string id = "";
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.RetryBuildAsync(projectId, id);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceRetryBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RetryBuild</summary>
        public void RetryBuild2()
        {
            // Snippet: RetryBuild(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/builds/[BUILD]";
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.RetryBuild(name);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceRetryBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RetryBuildAsync</summary>
        public async Task RetryBuild2Async()
        {
            // Snippet: RetryBuildAsync(string, CallSettings)
            // Additional: RetryBuildAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/builds/[BUILD]";
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.RetryBuildAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceRetryBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RetryBuild</summary>
        public void RetryBuild2ResourceNames()
        {
            // Snippet: RetryBuild(BuildName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BuildName name = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]");
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.RetryBuild(name);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceRetryBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RetryBuildAsync</summary>
        public async Task RetryBuild2ResourceNamesAsync()
        {
            // Snippet: RetryBuildAsync(BuildName, CallSettings)
            // Additional: RetryBuildAsync(BuildName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BuildName name = BuildName.FromProjectBuild("[PROJECT]", "[BUILD]");
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.RetryBuildAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceRetryBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for ApproveBuild</summary>
        public void ApproveBuildRequestObject()
        {
            // Snippet: ApproveBuild(ApproveBuildRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ApproveBuildRequest request = new ApproveBuildRequest
            {
                Name = "",
                ApprovalResult = new ApprovalResult(),
            };
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.ApproveBuild(request);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceApproveBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for ApproveBuildAsync</summary>
        public async Task ApproveBuildRequestObjectAsync()
        {
            // Snippet: ApproveBuildAsync(ApproveBuildRequest, CallSettings)
            // Additional: ApproveBuildAsync(ApproveBuildRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ApproveBuildRequest request = new ApproveBuildRequest
            {
                Name = "",
                ApprovalResult = new ApprovalResult(),
            };
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.ApproveBuildAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceApproveBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for ApproveBuild</summary>
        public void ApproveBuild()
        {
            // Snippet: ApproveBuild(string, ApprovalResult, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "";
            ApprovalResult approvalResult = new ApprovalResult();
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.ApproveBuild(name, approvalResult);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceApproveBuild(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for ApproveBuildAsync</summary>
        public async Task ApproveBuildAsync()
        {
            // Snippet: ApproveBuildAsync(string, ApprovalResult, CallSettings)
            // Additional: ApproveBuildAsync(string, ApprovalResult, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "";
            ApprovalResult approvalResult = new ApprovalResult();
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.ApproveBuildAsync(name, approvalResult);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceApproveBuildAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTrigger</summary>
        public void CreateBuildTriggerRequestObject()
        {
            // Snippet: CreateBuildTrigger(CreateBuildTriggerRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            CreateBuildTriggerRequest request = new CreateBuildTriggerRequest
            {
                ProjectId = "",
                Trigger = new BuildTrigger(),
                ParentAsProjectName = ProjectName.FromProject("[PROJECT]"),
            };
            // Make the request
            BuildTrigger response = cloudBuildClient.CreateBuildTrigger(request);
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTriggerAsync</summary>
        public async Task CreateBuildTriggerRequestObjectAsync()
        {
            // Snippet: CreateBuildTriggerAsync(CreateBuildTriggerRequest, CallSettings)
            // Additional: CreateBuildTriggerAsync(CreateBuildTriggerRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            CreateBuildTriggerRequest request = new CreateBuildTriggerRequest
            {
                ProjectId = "",
                Trigger = new BuildTrigger(),
                ParentAsProjectName = ProjectName.FromProject("[PROJECT]"),
            };
            // Make the request
            BuildTrigger response = await cloudBuildClient.CreateBuildTriggerAsync(request);
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTrigger</summary>
        public void CreateBuildTrigger1()
        {
            // Snippet: CreateBuildTrigger(string, BuildTrigger, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            BuildTrigger trigger = new BuildTrigger();
            // Make the request
            BuildTrigger response = cloudBuildClient.CreateBuildTrigger(projectId, trigger);
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTriggerAsync</summary>
        public async Task CreateBuildTrigger1Async()
        {
            // Snippet: CreateBuildTriggerAsync(string, BuildTrigger, CallSettings)
            // Additional: CreateBuildTriggerAsync(string, BuildTrigger, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            BuildTrigger trigger = new BuildTrigger();
            // Make the request
            BuildTrigger response = await cloudBuildClient.CreateBuildTriggerAsync(projectId, trigger);
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTrigger</summary>
        public void CreateBuildTrigger2()
        {
            // Snippet: CreateBuildTrigger(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]";
            // Make the request
            BuildTrigger response = cloudBuildClient.CreateBuildTrigger(parent);
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTriggerAsync</summary>
        public async Task CreateBuildTrigger2Async()
        {
            // Snippet: CreateBuildTriggerAsync(string, CallSettings)
            // Additional: CreateBuildTriggerAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]";
            // Make the request
            BuildTrigger response = await cloudBuildClient.CreateBuildTriggerAsync(parent);
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTrigger</summary>
        public void CreateBuildTrigger2ResourceNames1()
        {
            // Snippet: CreateBuildTrigger(ProjectName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ProjectName parent = ProjectName.FromProject("[PROJECT]");
            // Make the request
            BuildTrigger response = cloudBuildClient.CreateBuildTrigger(parent);
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTriggerAsync</summary>
        public async Task CreateBuildTrigger2ResourceNames1Async()
        {
            // Snippet: CreateBuildTriggerAsync(ProjectName, CallSettings)
            // Additional: CreateBuildTriggerAsync(ProjectName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ProjectName parent = ProjectName.FromProject("[PROJECT]");
            // Make the request
            BuildTrigger response = await cloudBuildClient.CreateBuildTriggerAsync(parent);
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTrigger</summary>
        public void CreateBuildTrigger2ResourceNames2()
        {
            // Snippet: CreateBuildTrigger(LocationName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            BuildTrigger response = cloudBuildClient.CreateBuildTrigger(parent);
            // End snippet
        }

        /// <summary>Snippet for CreateBuildTriggerAsync</summary>
        public async Task CreateBuildTrigger2ResourceNames2Async()
        {
            // Snippet: CreateBuildTriggerAsync(LocationName, CallSettings)
            // Additional: CreateBuildTriggerAsync(LocationName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            BuildTrigger response = await cloudBuildClient.CreateBuildTriggerAsync(parent);
            // End snippet
        }

        /// <summary>Snippet for GetBuildTrigger</summary>
        public void GetBuildTriggerRequestObject()
        {
            // Snippet: GetBuildTrigger(GetBuildTriggerRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            GetBuildTriggerRequest request = new GetBuildTriggerRequest
            {
                ProjectId = "",
                TriggerId = "",
                BuildTriggerName = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]"),
            };
            // Make the request
            BuildTrigger response = cloudBuildClient.GetBuildTrigger(request);
            // End snippet
        }

        /// <summary>Snippet for GetBuildTriggerAsync</summary>
        public async Task GetBuildTriggerRequestObjectAsync()
        {
            // Snippet: GetBuildTriggerAsync(GetBuildTriggerRequest, CallSettings)
            // Additional: GetBuildTriggerAsync(GetBuildTriggerRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            GetBuildTriggerRequest request = new GetBuildTriggerRequest
            {
                ProjectId = "",
                TriggerId = "",
                BuildTriggerName = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]"),
            };
            // Make the request
            BuildTrigger response = await cloudBuildClient.GetBuildTriggerAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetBuildTrigger</summary>
        public void GetBuildTrigger1()
        {
            // Snippet: GetBuildTrigger(string, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            string triggerId = "";
            // Make the request
            BuildTrigger response = cloudBuildClient.GetBuildTrigger(projectId, triggerId);
            // End snippet
        }

        /// <summary>Snippet for GetBuildTriggerAsync</summary>
        public async Task GetBuildTrigger1Async()
        {
            // Snippet: GetBuildTriggerAsync(string, string, CallSettings)
            // Additional: GetBuildTriggerAsync(string, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            string triggerId = "";
            // Make the request
            BuildTrigger response = await cloudBuildClient.GetBuildTriggerAsync(projectId, triggerId);
            // End snippet
        }

        /// <summary>Snippet for GetBuildTrigger</summary>
        public void GetBuildTrigger2()
        {
            // Snippet: GetBuildTrigger(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/triggers/[TRIGGER]";
            // Make the request
            BuildTrigger response = cloudBuildClient.GetBuildTrigger(name);
            // End snippet
        }

        /// <summary>Snippet for GetBuildTriggerAsync</summary>
        public async Task GetBuildTrigger2Async()
        {
            // Snippet: GetBuildTriggerAsync(string, CallSettings)
            // Additional: GetBuildTriggerAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/triggers/[TRIGGER]";
            // Make the request
            BuildTrigger response = await cloudBuildClient.GetBuildTriggerAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetBuildTrigger</summary>
        public void GetBuildTrigger2ResourceNames()
        {
            // Snippet: GetBuildTrigger(BuildTriggerName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BuildTriggerName name = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]");
            // Make the request
            BuildTrigger response = cloudBuildClient.GetBuildTrigger(name);
            // End snippet
        }

        /// <summary>Snippet for GetBuildTriggerAsync</summary>
        public async Task GetBuildTrigger2ResourceNamesAsync()
        {
            // Snippet: GetBuildTriggerAsync(BuildTriggerName, CallSettings)
            // Additional: GetBuildTriggerAsync(BuildTriggerName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BuildTriggerName name = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]");
            // Make the request
            BuildTrigger response = await cloudBuildClient.GetBuildTriggerAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListBuildTriggers</summary>
        public void ListBuildTriggersRequestObject()
        {
            // Snippet: ListBuildTriggers(ListBuildTriggersRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ListBuildTriggersRequest request = new ListBuildTriggersRequest
            {
                ProjectId = "",
                ParentAsProjectName = ProjectName.FromProject("[PROJECT]"),
            };
            // Make the request
            PagedEnumerable<ListBuildTriggersResponse, BuildTrigger> response = cloudBuildClient.ListBuildTriggers(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (BuildTrigger item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBuildTriggersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BuildTrigger item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BuildTrigger> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BuildTrigger item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBuildTriggersAsync</summary>
        public async Task ListBuildTriggersRequestObjectAsync()
        {
            // Snippet: ListBuildTriggersAsync(ListBuildTriggersRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ListBuildTriggersRequest request = new ListBuildTriggersRequest
            {
                ProjectId = "",
                ParentAsProjectName = ProjectName.FromProject("[PROJECT]"),
            };
            // Make the request
            PagedAsyncEnumerable<ListBuildTriggersResponse, BuildTrigger> response = cloudBuildClient.ListBuildTriggersAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (BuildTrigger item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBuildTriggersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BuildTrigger item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BuildTrigger> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BuildTrigger item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBuildTriggers</summary>
        public void ListBuildTriggers()
        {
            // Snippet: ListBuildTriggers(string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            // Make the request
            PagedEnumerable<ListBuildTriggersResponse, BuildTrigger> response = cloudBuildClient.ListBuildTriggers(projectId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (BuildTrigger item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBuildTriggersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BuildTrigger item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BuildTrigger> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BuildTrigger item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBuildTriggersAsync</summary>
        public async Task ListBuildTriggersAsync()
        {
            // Snippet: ListBuildTriggersAsync(string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            // Make the request
            PagedAsyncEnumerable<ListBuildTriggersResponse, BuildTrigger> response = cloudBuildClient.ListBuildTriggersAsync(projectId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (BuildTrigger item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBuildTriggersResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BuildTrigger item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BuildTrigger> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BuildTrigger item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for DeleteBuildTrigger</summary>
        public void DeleteBuildTriggerRequestObject()
        {
            // Snippet: DeleteBuildTrigger(DeleteBuildTriggerRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            DeleteBuildTriggerRequest request = new DeleteBuildTriggerRequest
            {
                ProjectId = "",
                TriggerId = "",
                BuildTriggerName = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]"),
            };
            // Make the request
            cloudBuildClient.DeleteBuildTrigger(request);
            // End snippet
        }

        /// <summary>Snippet for DeleteBuildTriggerAsync</summary>
        public async Task DeleteBuildTriggerRequestObjectAsync()
        {
            // Snippet: DeleteBuildTriggerAsync(DeleteBuildTriggerRequest, CallSettings)
            // Additional: DeleteBuildTriggerAsync(DeleteBuildTriggerRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            DeleteBuildTriggerRequest request = new DeleteBuildTriggerRequest
            {
                ProjectId = "",
                TriggerId = "",
                BuildTriggerName = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]"),
            };
            // Make the request
            await cloudBuildClient.DeleteBuildTriggerAsync(request);
            // End snippet
        }

        /// <summary>Snippet for DeleteBuildTrigger</summary>
        public void DeleteBuildTrigger1()
        {
            // Snippet: DeleteBuildTrigger(string, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            string triggerId = "";
            // Make the request
            cloudBuildClient.DeleteBuildTrigger(projectId, triggerId);
            // End snippet
        }

        /// <summary>Snippet for DeleteBuildTriggerAsync</summary>
        public async Task DeleteBuildTrigger1Async()
        {
            // Snippet: DeleteBuildTriggerAsync(string, string, CallSettings)
            // Additional: DeleteBuildTriggerAsync(string, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            string triggerId = "";
            // Make the request
            await cloudBuildClient.DeleteBuildTriggerAsync(projectId, triggerId);
            // End snippet
        }

        /// <summary>Snippet for DeleteBuildTrigger</summary>
        public void DeleteBuildTrigger2()
        {
            // Snippet: DeleteBuildTrigger(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/triggers/[TRIGGER]";
            // Make the request
            cloudBuildClient.DeleteBuildTrigger(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteBuildTriggerAsync</summary>
        public async Task DeleteBuildTrigger2Async()
        {
            // Snippet: DeleteBuildTriggerAsync(string, CallSettings)
            // Additional: DeleteBuildTriggerAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/triggers/[TRIGGER]";
            // Make the request
            await cloudBuildClient.DeleteBuildTriggerAsync(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteBuildTrigger</summary>
        public void DeleteBuildTrigger2ResourceNames()
        {
            // Snippet: DeleteBuildTrigger(BuildTriggerName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BuildTriggerName name = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]");
            // Make the request
            cloudBuildClient.DeleteBuildTrigger(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteBuildTriggerAsync</summary>
        public async Task DeleteBuildTrigger2ResourceNamesAsync()
        {
            // Snippet: DeleteBuildTriggerAsync(BuildTriggerName, CallSettings)
            // Additional: DeleteBuildTriggerAsync(BuildTriggerName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BuildTriggerName name = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]");
            // Make the request
            await cloudBuildClient.DeleteBuildTriggerAsync(name);
            // End snippet
        }

        /// <summary>Snippet for UpdateBuildTrigger</summary>
        public void UpdateBuildTriggerRequestObject()
        {
            // Snippet: UpdateBuildTrigger(UpdateBuildTriggerRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            UpdateBuildTriggerRequest request = new UpdateBuildTriggerRequest
            {
                ProjectId = "",
                TriggerId = "",
                Trigger = new BuildTrigger(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            BuildTrigger response = cloudBuildClient.UpdateBuildTrigger(request);
            // End snippet
        }

        /// <summary>Snippet for UpdateBuildTriggerAsync</summary>
        public async Task UpdateBuildTriggerRequestObjectAsync()
        {
            // Snippet: UpdateBuildTriggerAsync(UpdateBuildTriggerRequest, CallSettings)
            // Additional: UpdateBuildTriggerAsync(UpdateBuildTriggerRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            UpdateBuildTriggerRequest request = new UpdateBuildTriggerRequest
            {
                ProjectId = "",
                TriggerId = "",
                Trigger = new BuildTrigger(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            BuildTrigger response = await cloudBuildClient.UpdateBuildTriggerAsync(request);
            // End snippet
        }

        /// <summary>Snippet for UpdateBuildTrigger</summary>
        public void UpdateBuildTrigger()
        {
            // Snippet: UpdateBuildTrigger(string, string, BuildTrigger, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            string triggerId = "";
            BuildTrigger trigger = new BuildTrigger();
            // Make the request
            BuildTrigger response = cloudBuildClient.UpdateBuildTrigger(projectId, triggerId, trigger);
            // End snippet
        }

        /// <summary>Snippet for UpdateBuildTriggerAsync</summary>
        public async Task UpdateBuildTriggerAsync()
        {
            // Snippet: UpdateBuildTriggerAsync(string, string, BuildTrigger, CallSettings)
            // Additional: UpdateBuildTriggerAsync(string, string, BuildTrigger, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            string triggerId = "";
            BuildTrigger trigger = new BuildTrigger();
            // Make the request
            BuildTrigger response = await cloudBuildClient.UpdateBuildTriggerAsync(projectId, triggerId, trigger);
            // End snippet
        }

        /// <summary>Snippet for RunBuildTrigger</summary>
        public void RunBuildTriggerRequestObject()
        {
            // Snippet: RunBuildTrigger(RunBuildTriggerRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            RunBuildTriggerRequest request = new RunBuildTriggerRequest
            {
                ProjectId = "",
                TriggerId = "",
                Source = new RepoSource(),
                BuildTriggerName = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]"),
            };
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.RunBuildTrigger(request);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceRunBuildTrigger(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RunBuildTriggerAsync</summary>
        public async Task RunBuildTriggerRequestObjectAsync()
        {
            // Snippet: RunBuildTriggerAsync(RunBuildTriggerRequest, CallSettings)
            // Additional: RunBuildTriggerAsync(RunBuildTriggerRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            RunBuildTriggerRequest request = new RunBuildTriggerRequest
            {
                ProjectId = "",
                TriggerId = "",
                Source = new RepoSource(),
                BuildTriggerName = BuildTriggerName.FromProjectTrigger("[PROJECT]", "[TRIGGER]"),
            };
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.RunBuildTriggerAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceRunBuildTriggerAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RunBuildTrigger</summary>
        public void RunBuildTrigger()
        {
            // Snippet: RunBuildTrigger(string, string, RepoSource, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string projectId = "";
            string triggerId = "";
            RepoSource source = new RepoSource();
            // Make the request
            Operation<Build, BuildOperationMetadata> response = cloudBuildClient.RunBuildTrigger(projectId, triggerId, source);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceRunBuildTrigger(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for RunBuildTriggerAsync</summary>
        public async Task RunBuildTriggerAsync()
        {
            // Snippet: RunBuildTriggerAsync(string, string, RepoSource, CallSettings)
            // Additional: RunBuildTriggerAsync(string, string, RepoSource, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string projectId = "";
            string triggerId = "";
            RepoSource source = new RepoSource();
            // Make the request
            Operation<Build, BuildOperationMetadata> response = await cloudBuildClient.RunBuildTriggerAsync(projectId, triggerId, source);

            // Poll until the returned long-running operation is complete
            Operation<Build, BuildOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Build result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Build, BuildOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceRunBuildTriggerAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Build retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for ReceiveGitHubDotComWebhook</summary>
        public void ReceiveGitHubDotComWebhookRequestObject()
        {
            // Snippet: ReceiveGitHubDotComWebhook(WebhookRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            WebhookRequest request = new WebhookRequest
            {
                Body = new HttpBody(),
                WebhookKey = "",
            };
            // Make the request
            cloudBuildClient.ReceiveGitHubDotComWebhook(request);
            // End snippet
        }

        /// <summary>Snippet for ReceiveGitHubDotComWebhookAsync</summary>
        public async Task ReceiveGitHubDotComWebhookRequestObjectAsync()
        {
            // Snippet: ReceiveGitHubDotComWebhookAsync(WebhookRequest, CallSettings)
            // Additional: ReceiveGitHubDotComWebhookAsync(WebhookRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            WebhookRequest request = new WebhookRequest
            {
                Body = new HttpBody(),
                WebhookKey = "",
            };
            // Make the request
            await cloudBuildClient.ReceiveGitHubDotComWebhookAsync(request);
            // End snippet
        }

        /// <summary>Snippet for ReceiveRegionalWebhook</summary>
        public void ReceiveRegionalWebhookRequestObject()
        {
            // Snippet: ReceiveRegionalWebhook(RegionalWebhookRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            RegionalWebhookRequest request = new RegionalWebhookRequest
            {
                Location = "",
                Body = new HttpBody(),
                WebhookKey = "",
            };
            // Make the request
            cloudBuildClient.ReceiveRegionalWebhook(request);
            // End snippet
        }

        /// <summary>Snippet for ReceiveRegionalWebhookAsync</summary>
        public async Task ReceiveRegionalWebhookRequestObjectAsync()
        {
            // Snippet: ReceiveRegionalWebhookAsync(RegionalWebhookRequest, CallSettings)
            // Additional: ReceiveRegionalWebhookAsync(RegionalWebhookRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            RegionalWebhookRequest request = new RegionalWebhookRequest
            {
                Location = "",
                Body = new HttpBody(),
                WebhookKey = "",
            };
            // Make the request
            await cloudBuildClient.ReceiveRegionalWebhookAsync(request);
            // End snippet
        }

        /// <summary>Snippet for ReceiveWebhook</summary>
        public void ReceiveWebhookRequestObject()
        {
            // Snippet: ReceiveWebhook(WebhookRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            WebhookRequest request = new WebhookRequest
            {
                Body = new HttpBody(),
                WebhookKey = "",
            };
            // Make the request
            cloudBuildClient.ReceiveWebhook(request);
            // End snippet
        }

        /// <summary>Snippet for ReceiveWebhookAsync</summary>
        public async Task ReceiveWebhookRequestObjectAsync()
        {
            // Snippet: ReceiveWebhookAsync(WebhookRequest, CallSettings)
            // Additional: ReceiveWebhookAsync(WebhookRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            WebhookRequest request = new WebhookRequest
            {
                Body = new HttpBody(),
                WebhookKey = "",
            };
            // Make the request
            await cloudBuildClient.ReceiveWebhookAsync(request);
            // End snippet
        }

        /// <summary>Snippet for ReceiveTriggerWebhook</summary>
        public void ReceiveTriggerWebhookRequestObject()
        {
            // Snippet: ReceiveTriggerWebhook(ReceiveTriggerWebhookRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ReceiveTriggerWebhookRequest request = new ReceiveTriggerWebhookRequest
            {
                Body = new HttpBody(),
                ProjectId = "",
                Trigger = "",
                Secret = "",
                Name = "",
            };
            // Make the request
            ReceiveTriggerWebhookResponse response = cloudBuildClient.ReceiveTriggerWebhook(request);
            // End snippet
        }

        /// <summary>Snippet for ReceiveTriggerWebhookAsync</summary>
        public async Task ReceiveTriggerWebhookRequestObjectAsync()
        {
            // Snippet: ReceiveTriggerWebhookAsync(ReceiveTriggerWebhookRequest, CallSettings)
            // Additional: ReceiveTriggerWebhookAsync(ReceiveTriggerWebhookRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ReceiveTriggerWebhookRequest request = new ReceiveTriggerWebhookRequest
            {
                Body = new HttpBody(),
                ProjectId = "",
                Trigger = "",
                Secret = "",
                Name = "",
            };
            // Make the request
            ReceiveTriggerWebhookResponse response = await cloudBuildClient.ReceiveTriggerWebhookAsync(request);
            // End snippet
        }

        /// <summary>Snippet for CreateBitbucketServerConfig</summary>
        public void CreateBitbucketServerConfigRequestObject()
        {
            // Snippet: CreateBitbucketServerConfig(CreateBitbucketServerConfigRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            CreateBitbucketServerConfigRequest request = new CreateBitbucketServerConfigRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                BitbucketServerConfig = new BitbucketServerConfig(),
                BitbucketServerConfigId = "",
            };
            // Make the request
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> response = cloudBuildClient.CreateBitbucketServerConfig(request);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateBitbucketServerConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBitbucketServerConfigAsync</summary>
        public async Task CreateBitbucketServerConfigRequestObjectAsync()
        {
            // Snippet: CreateBitbucketServerConfigAsync(CreateBitbucketServerConfigRequest, CallSettings)
            // Additional: CreateBitbucketServerConfigAsync(CreateBitbucketServerConfigRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            CreateBitbucketServerConfigRequest request = new CreateBitbucketServerConfigRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                BitbucketServerConfig = new BitbucketServerConfig(),
                BitbucketServerConfigId = "",
            };
            // Make the request
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> response = await cloudBuildClient.CreateBitbucketServerConfigAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateBitbucketServerConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBitbucketServerConfig</summary>
        public void CreateBitbucketServerConfig()
        {
            // Snippet: CreateBitbucketServerConfig(string, BitbucketServerConfig, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            BitbucketServerConfig bitbucketServerConfig = new BitbucketServerConfig();
            string bitbucketServerConfigId = "";
            // Make the request
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> response = cloudBuildClient.CreateBitbucketServerConfig(parent, bitbucketServerConfig, bitbucketServerConfigId);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateBitbucketServerConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBitbucketServerConfigAsync</summary>
        public async Task CreateBitbucketServerConfigAsync()
        {
            // Snippet: CreateBitbucketServerConfigAsync(string, BitbucketServerConfig, string, CallSettings)
            // Additional: CreateBitbucketServerConfigAsync(string, BitbucketServerConfig, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            BitbucketServerConfig bitbucketServerConfig = new BitbucketServerConfig();
            string bitbucketServerConfigId = "";
            // Make the request
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> response = await cloudBuildClient.CreateBitbucketServerConfigAsync(parent, bitbucketServerConfig, bitbucketServerConfigId);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateBitbucketServerConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBitbucketServerConfig</summary>
        public void CreateBitbucketServerConfigResourceNames()
        {
            // Snippet: CreateBitbucketServerConfig(LocationName, BitbucketServerConfig, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            BitbucketServerConfig bitbucketServerConfig = new BitbucketServerConfig();
            string bitbucketServerConfigId = "";
            // Make the request
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> response = cloudBuildClient.CreateBitbucketServerConfig(parent, bitbucketServerConfig, bitbucketServerConfigId);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateBitbucketServerConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateBitbucketServerConfigAsync</summary>
        public async Task CreateBitbucketServerConfigResourceNamesAsync()
        {
            // Snippet: CreateBitbucketServerConfigAsync(LocationName, BitbucketServerConfig, string, CallSettings)
            // Additional: CreateBitbucketServerConfigAsync(LocationName, BitbucketServerConfig, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            BitbucketServerConfig bitbucketServerConfig = new BitbucketServerConfig();
            string bitbucketServerConfigId = "";
            // Make the request
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> response = await cloudBuildClient.CreateBitbucketServerConfigAsync(parent, bitbucketServerConfig, bitbucketServerConfigId);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, CreateBitbucketServerConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateBitbucketServerConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateBitbucketServerConfig</summary>
        public void UpdateBitbucketServerConfigRequestObject()
        {
            // Snippet: UpdateBitbucketServerConfig(UpdateBitbucketServerConfigRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            UpdateBitbucketServerConfigRequest request = new UpdateBitbucketServerConfigRequest
            {
                BitbucketServerConfig = new BitbucketServerConfig(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> response = cloudBuildClient.UpdateBitbucketServerConfig(request);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceUpdateBitbucketServerConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateBitbucketServerConfigAsync</summary>
        public async Task UpdateBitbucketServerConfigRequestObjectAsync()
        {
            // Snippet: UpdateBitbucketServerConfigAsync(UpdateBitbucketServerConfigRequest, CallSettings)
            // Additional: UpdateBitbucketServerConfigAsync(UpdateBitbucketServerConfigRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            UpdateBitbucketServerConfigRequest request = new UpdateBitbucketServerConfigRequest
            {
                BitbucketServerConfig = new BitbucketServerConfig(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> response = await cloudBuildClient.UpdateBitbucketServerConfigAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceUpdateBitbucketServerConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateBitbucketServerConfig</summary>
        public void UpdateBitbucketServerConfig()
        {
            // Snippet: UpdateBitbucketServerConfig(BitbucketServerConfig, FieldMask, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BitbucketServerConfig bitbucketServerConfig = new BitbucketServerConfig();
            FieldMask updateMask = new FieldMask();
            // Make the request
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> response = cloudBuildClient.UpdateBitbucketServerConfig(bitbucketServerConfig, updateMask);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceUpdateBitbucketServerConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateBitbucketServerConfigAsync</summary>
        public async Task UpdateBitbucketServerConfigAsync()
        {
            // Snippet: UpdateBitbucketServerConfigAsync(BitbucketServerConfig, FieldMask, CallSettings)
            // Additional: UpdateBitbucketServerConfigAsync(BitbucketServerConfig, FieldMask, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BitbucketServerConfig bitbucketServerConfig = new BitbucketServerConfig();
            FieldMask updateMask = new FieldMask();
            // Make the request
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> response = await cloudBuildClient.UpdateBitbucketServerConfigAsync(bitbucketServerConfig, updateMask);

            // Poll until the returned long-running operation is complete
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            BitbucketServerConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BitbucketServerConfig, UpdateBitbucketServerConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceUpdateBitbucketServerConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BitbucketServerConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for GetBitbucketServerConfig</summary>
        public void GetBitbucketServerConfigRequestObject()
        {
            // Snippet: GetBitbucketServerConfig(GetBitbucketServerConfigRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            GetBitbucketServerConfigRequest request = new GetBitbucketServerConfigRequest
            {
                BitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
            };
            // Make the request
            BitbucketServerConfig response = cloudBuildClient.GetBitbucketServerConfig(request);
            // End snippet
        }

        /// <summary>Snippet for GetBitbucketServerConfigAsync</summary>
        public async Task GetBitbucketServerConfigRequestObjectAsync()
        {
            // Snippet: GetBitbucketServerConfigAsync(GetBitbucketServerConfigRequest, CallSettings)
            // Additional: GetBitbucketServerConfigAsync(GetBitbucketServerConfigRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            GetBitbucketServerConfigRequest request = new GetBitbucketServerConfigRequest
            {
                BitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
            };
            // Make the request
            BitbucketServerConfig response = await cloudBuildClient.GetBitbucketServerConfigAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetBitbucketServerConfig</summary>
        public void GetBitbucketServerConfig()
        {
            // Snippet: GetBitbucketServerConfig(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/bitbucketServerConfigs/[CONFIG]";
            // Make the request
            BitbucketServerConfig response = cloudBuildClient.GetBitbucketServerConfig(name);
            // End snippet
        }

        /// <summary>Snippet for GetBitbucketServerConfigAsync</summary>
        public async Task GetBitbucketServerConfigAsync()
        {
            // Snippet: GetBitbucketServerConfigAsync(string, CallSettings)
            // Additional: GetBitbucketServerConfigAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/bitbucketServerConfigs/[CONFIG]";
            // Make the request
            BitbucketServerConfig response = await cloudBuildClient.GetBitbucketServerConfigAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetBitbucketServerConfig</summary>
        public void GetBitbucketServerConfigResourceNames()
        {
            // Snippet: GetBitbucketServerConfig(BitbucketServerConfigName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BitbucketServerConfigName name = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]");
            // Make the request
            BitbucketServerConfig response = cloudBuildClient.GetBitbucketServerConfig(name);
            // End snippet
        }

        /// <summary>Snippet for GetBitbucketServerConfigAsync</summary>
        public async Task GetBitbucketServerConfigResourceNamesAsync()
        {
            // Snippet: GetBitbucketServerConfigAsync(BitbucketServerConfigName, CallSettings)
            // Additional: GetBitbucketServerConfigAsync(BitbucketServerConfigName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BitbucketServerConfigName name = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]");
            // Make the request
            BitbucketServerConfig response = await cloudBuildClient.GetBitbucketServerConfigAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerConfigs</summary>
        public void ListBitbucketServerConfigsRequestObject()
        {
            // Snippet: ListBitbucketServerConfigs(ListBitbucketServerConfigsRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ListBitbucketServerConfigsRequest request = new ListBitbucketServerConfigsRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            PagedEnumerable<ListBitbucketServerConfigsResponse, BitbucketServerConfig> response = cloudBuildClient.ListBitbucketServerConfigs(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (BitbucketServerConfig item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBitbucketServerConfigsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerConfig item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerConfig> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerConfig item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerConfigsAsync</summary>
        public async Task ListBitbucketServerConfigsRequestObjectAsync()
        {
            // Snippet: ListBitbucketServerConfigsAsync(ListBitbucketServerConfigsRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ListBitbucketServerConfigsRequest request = new ListBitbucketServerConfigsRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            PagedAsyncEnumerable<ListBitbucketServerConfigsResponse, BitbucketServerConfig> response = cloudBuildClient.ListBitbucketServerConfigsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (BitbucketServerConfig item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBitbucketServerConfigsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerConfig item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerConfig> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerConfig item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerConfigs</summary>
        public void ListBitbucketServerConfigs()
        {
            // Snippet: ListBitbucketServerConfigs(string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedEnumerable<ListBitbucketServerConfigsResponse, BitbucketServerConfig> response = cloudBuildClient.ListBitbucketServerConfigs(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (BitbucketServerConfig item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBitbucketServerConfigsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerConfig item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerConfig> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerConfig item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerConfigsAsync</summary>
        public async Task ListBitbucketServerConfigsAsync()
        {
            // Snippet: ListBitbucketServerConfigsAsync(string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedAsyncEnumerable<ListBitbucketServerConfigsResponse, BitbucketServerConfig> response = cloudBuildClient.ListBitbucketServerConfigsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (BitbucketServerConfig item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBitbucketServerConfigsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerConfig item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerConfig> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerConfig item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerConfigs</summary>
        public void ListBitbucketServerConfigsResourceNames()
        {
            // Snippet: ListBitbucketServerConfigs(LocationName, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedEnumerable<ListBitbucketServerConfigsResponse, BitbucketServerConfig> response = cloudBuildClient.ListBitbucketServerConfigs(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (BitbucketServerConfig item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBitbucketServerConfigsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerConfig item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerConfig> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerConfig item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerConfigsAsync</summary>
        public async Task ListBitbucketServerConfigsResourceNamesAsync()
        {
            // Snippet: ListBitbucketServerConfigsAsync(LocationName, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedAsyncEnumerable<ListBitbucketServerConfigsResponse, BitbucketServerConfig> response = cloudBuildClient.ListBitbucketServerConfigsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (BitbucketServerConfig item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBitbucketServerConfigsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerConfig item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerConfig> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerConfig item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for DeleteBitbucketServerConfig</summary>
        public void DeleteBitbucketServerConfigRequestObject()
        {
            // Snippet: DeleteBitbucketServerConfig(DeleteBitbucketServerConfigRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            DeleteBitbucketServerConfigRequest request = new DeleteBitbucketServerConfigRequest
            {
                BitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
            };
            // Make the request
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> response = cloudBuildClient.DeleteBitbucketServerConfig(request);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceDeleteBitbucketServerConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteBitbucketServerConfigAsync</summary>
        public async Task DeleteBitbucketServerConfigRequestObjectAsync()
        {
            // Snippet: DeleteBitbucketServerConfigAsync(DeleteBitbucketServerConfigRequest, CallSettings)
            // Additional: DeleteBitbucketServerConfigAsync(DeleteBitbucketServerConfigRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            DeleteBitbucketServerConfigRequest request = new DeleteBitbucketServerConfigRequest
            {
                BitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
            };
            // Make the request
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> response = await cloudBuildClient.DeleteBitbucketServerConfigAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceDeleteBitbucketServerConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteBitbucketServerConfig</summary>
        public void DeleteBitbucketServerConfig()
        {
            // Snippet: DeleteBitbucketServerConfig(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/bitbucketServerConfigs/[CONFIG]";
            // Make the request
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> response = cloudBuildClient.DeleteBitbucketServerConfig(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceDeleteBitbucketServerConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteBitbucketServerConfigAsync</summary>
        public async Task DeleteBitbucketServerConfigAsync()
        {
            // Snippet: DeleteBitbucketServerConfigAsync(string, CallSettings)
            // Additional: DeleteBitbucketServerConfigAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/bitbucketServerConfigs/[CONFIG]";
            // Make the request
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> response = await cloudBuildClient.DeleteBitbucketServerConfigAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceDeleteBitbucketServerConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteBitbucketServerConfig</summary>
        public void DeleteBitbucketServerConfigResourceNames()
        {
            // Snippet: DeleteBitbucketServerConfig(BitbucketServerConfigName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BitbucketServerConfigName name = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]");
            // Make the request
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> response = cloudBuildClient.DeleteBitbucketServerConfig(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceDeleteBitbucketServerConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteBitbucketServerConfigAsync</summary>
        public async Task DeleteBitbucketServerConfigResourceNamesAsync()
        {
            // Snippet: DeleteBitbucketServerConfigAsync(BitbucketServerConfigName, CallSettings)
            // Additional: DeleteBitbucketServerConfigAsync(BitbucketServerConfigName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BitbucketServerConfigName name = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]");
            // Make the request
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> response = await cloudBuildClient.DeleteBitbucketServerConfigAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteBitbucketServerConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceDeleteBitbucketServerConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerRepositories</summary>
        public void ListBitbucketServerRepositoriesRequestObject()
        {
            // Snippet: ListBitbucketServerRepositories(ListBitbucketServerRepositoriesRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ListBitbucketServerRepositoriesRequest request = new ListBitbucketServerRepositoriesRequest
            {
                ParentAsBitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
            };
            // Make the request
            PagedEnumerable<ListBitbucketServerRepositoriesResponse, BitbucketServerRepository> response = cloudBuildClient.ListBitbucketServerRepositories(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (BitbucketServerRepository item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBitbucketServerRepositoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerRepository item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerRepository> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerRepository item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerRepositoriesAsync</summary>
        public async Task ListBitbucketServerRepositoriesRequestObjectAsync()
        {
            // Snippet: ListBitbucketServerRepositoriesAsync(ListBitbucketServerRepositoriesRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ListBitbucketServerRepositoriesRequest request = new ListBitbucketServerRepositoriesRequest
            {
                ParentAsBitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
            };
            // Make the request
            PagedAsyncEnumerable<ListBitbucketServerRepositoriesResponse, BitbucketServerRepository> response = cloudBuildClient.ListBitbucketServerRepositoriesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (BitbucketServerRepository item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBitbucketServerRepositoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerRepository item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerRepository> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerRepository item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerRepositories</summary>
        public void ListBitbucketServerRepositories()
        {
            // Snippet: ListBitbucketServerRepositories(string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]/bitbucketServerConfigs/[CONFIG]";
            // Make the request
            PagedEnumerable<ListBitbucketServerRepositoriesResponse, BitbucketServerRepository> response = cloudBuildClient.ListBitbucketServerRepositories(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (BitbucketServerRepository item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBitbucketServerRepositoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerRepository item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerRepository> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerRepository item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerRepositoriesAsync</summary>
        public async Task ListBitbucketServerRepositoriesAsync()
        {
            // Snippet: ListBitbucketServerRepositoriesAsync(string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]/bitbucketServerConfigs/[CONFIG]";
            // Make the request
            PagedAsyncEnumerable<ListBitbucketServerRepositoriesResponse, BitbucketServerRepository> response = cloudBuildClient.ListBitbucketServerRepositoriesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (BitbucketServerRepository item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBitbucketServerRepositoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerRepository item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerRepository> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerRepository item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerRepositories</summary>
        public void ListBitbucketServerRepositoriesResourceNames()
        {
            // Snippet: ListBitbucketServerRepositories(BitbucketServerConfigName, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BitbucketServerConfigName parent = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]");
            // Make the request
            PagedEnumerable<ListBitbucketServerRepositoriesResponse, BitbucketServerRepository> response = cloudBuildClient.ListBitbucketServerRepositories(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (BitbucketServerRepository item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListBitbucketServerRepositoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerRepository item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerRepository> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerRepository item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListBitbucketServerRepositoriesAsync</summary>
        public async Task ListBitbucketServerRepositoriesResourceNamesAsync()
        {
            // Snippet: ListBitbucketServerRepositoriesAsync(BitbucketServerConfigName, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BitbucketServerConfigName parent = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]");
            // Make the request
            PagedAsyncEnumerable<ListBitbucketServerRepositoriesResponse, BitbucketServerRepository> response = cloudBuildClient.ListBitbucketServerRepositoriesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (BitbucketServerRepository item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListBitbucketServerRepositoriesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (BitbucketServerRepository item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<BitbucketServerRepository> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (BitbucketServerRepository item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for RemoveBitbucketServerConnectedRepository</summary>
        public void RemoveBitbucketServerConnectedRepositoryRequestObject()
        {
            // Snippet: RemoveBitbucketServerConnectedRepository(RemoveBitbucketServerConnectedRepositoryRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            RemoveBitbucketServerConnectedRepositoryRequest request = new RemoveBitbucketServerConnectedRepositoryRequest
            {
                ConfigAsBitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
                ConnectedRepository = new BitbucketServerRepositoryId(),
            };
            // Make the request
            cloudBuildClient.RemoveBitbucketServerConnectedRepository(request);
            // End snippet
        }

        /// <summary>Snippet for RemoveBitbucketServerConnectedRepositoryAsync</summary>
        public async Task RemoveBitbucketServerConnectedRepositoryRequestObjectAsync()
        {
            // Snippet: RemoveBitbucketServerConnectedRepositoryAsync(RemoveBitbucketServerConnectedRepositoryRequest, CallSettings)
            // Additional: RemoveBitbucketServerConnectedRepositoryAsync(RemoveBitbucketServerConnectedRepositoryRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            RemoveBitbucketServerConnectedRepositoryRequest request = new RemoveBitbucketServerConnectedRepositoryRequest
            {
                ConfigAsBitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
                ConnectedRepository = new BitbucketServerRepositoryId(),
            };
            // Make the request
            await cloudBuildClient.RemoveBitbucketServerConnectedRepositoryAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchCreateBitbucketServerConnectedRepositories</summary>
        public void BatchCreateBitbucketServerConnectedRepositoriesRequestObject()
        {
            // Snippet: BatchCreateBitbucketServerConnectedRepositories(BatchCreateBitbucketServerConnectedRepositoriesRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BatchCreateBitbucketServerConnectedRepositoriesRequest request = new BatchCreateBitbucketServerConnectedRepositoriesRequest
            {
                ParentAsBitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
                Requests =
                {
                    new CreateBitbucketServerConnectedRepositoryRequest(),
                },
            };
            // Make the request
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> response = cloudBuildClient.BatchCreateBitbucketServerConnectedRepositories(request);

            // Poll until the returned long-running operation is complete
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            BatchCreateBitbucketServerConnectedRepositoriesResponse result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> retrievedResponse = cloudBuildClient.PollOnceBatchCreateBitbucketServerConnectedRepositories(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BatchCreateBitbucketServerConnectedRepositoriesResponse retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for BatchCreateBitbucketServerConnectedRepositoriesAsync</summary>
        public async Task BatchCreateBitbucketServerConnectedRepositoriesRequestObjectAsync()
        {
            // Snippet: BatchCreateBitbucketServerConnectedRepositoriesAsync(BatchCreateBitbucketServerConnectedRepositoriesRequest, CallSettings)
            // Additional: BatchCreateBitbucketServerConnectedRepositoriesAsync(BatchCreateBitbucketServerConnectedRepositoriesRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BatchCreateBitbucketServerConnectedRepositoriesRequest request = new BatchCreateBitbucketServerConnectedRepositoriesRequest
            {
                ParentAsBitbucketServerConfigName = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]"),
                Requests =
                {
                    new CreateBitbucketServerConnectedRepositoryRequest(),
                },
            };
            // Make the request
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> response = await cloudBuildClient.BatchCreateBitbucketServerConnectedRepositoriesAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            BatchCreateBitbucketServerConnectedRepositoriesResponse result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> retrievedResponse = await cloudBuildClient.PollOnceBatchCreateBitbucketServerConnectedRepositoriesAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BatchCreateBitbucketServerConnectedRepositoriesResponse retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for BatchCreateBitbucketServerConnectedRepositories</summary>
        public void BatchCreateBitbucketServerConnectedRepositories()
        {
            // Snippet: BatchCreateBitbucketServerConnectedRepositories(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]/bitbucketServerConfigs/[CONFIG]";
            // Make the request
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> response = cloudBuildClient.BatchCreateBitbucketServerConnectedRepositories(parent);

            // Poll until the returned long-running operation is complete
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            BatchCreateBitbucketServerConnectedRepositoriesResponse result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> retrievedResponse = cloudBuildClient.PollOnceBatchCreateBitbucketServerConnectedRepositories(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BatchCreateBitbucketServerConnectedRepositoriesResponse retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for BatchCreateBitbucketServerConnectedRepositoriesAsync</summary>
        public async Task BatchCreateBitbucketServerConnectedRepositoriesAsync()
        {
            // Snippet: BatchCreateBitbucketServerConnectedRepositoriesAsync(string, CallSettings)
            // Additional: BatchCreateBitbucketServerConnectedRepositoriesAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]/bitbucketServerConfigs/[CONFIG]";
            // Make the request
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> response = await cloudBuildClient.BatchCreateBitbucketServerConnectedRepositoriesAsync(parent);

            // Poll until the returned long-running operation is complete
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            BatchCreateBitbucketServerConnectedRepositoriesResponse result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> retrievedResponse = await cloudBuildClient.PollOnceBatchCreateBitbucketServerConnectedRepositoriesAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BatchCreateBitbucketServerConnectedRepositoriesResponse retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for BatchCreateBitbucketServerConnectedRepositories</summary>
        public void BatchCreateBitbucketServerConnectedRepositoriesResourceNames()
        {
            // Snippet: BatchCreateBitbucketServerConnectedRepositories(BitbucketServerConfigName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            BitbucketServerConfigName parent = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]");
            // Make the request
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> response = cloudBuildClient.BatchCreateBitbucketServerConnectedRepositories(parent);

            // Poll until the returned long-running operation is complete
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            BatchCreateBitbucketServerConnectedRepositoriesResponse result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> retrievedResponse = cloudBuildClient.PollOnceBatchCreateBitbucketServerConnectedRepositories(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BatchCreateBitbucketServerConnectedRepositoriesResponse retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for BatchCreateBitbucketServerConnectedRepositoriesAsync</summary>
        public async Task BatchCreateBitbucketServerConnectedRepositoriesResourceNamesAsync()
        {
            // Snippet: BatchCreateBitbucketServerConnectedRepositoriesAsync(BitbucketServerConfigName, CallSettings)
            // Additional: BatchCreateBitbucketServerConnectedRepositoriesAsync(BitbucketServerConfigName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            BitbucketServerConfigName parent = BitbucketServerConfigName.FromProjectLocationConfig("[PROJECT]", "[LOCATION]", "[CONFIG]");
            // Make the request
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> response = await cloudBuildClient.BatchCreateBitbucketServerConnectedRepositoriesAsync(parent);

            // Poll until the returned long-running operation is complete
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            BatchCreateBitbucketServerConnectedRepositoriesResponse result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<BatchCreateBitbucketServerConnectedRepositoriesResponse, BatchCreateBitbucketServerConnectedRepositoriesResponseMetadata> retrievedResponse = await cloudBuildClient.PollOnceBatchCreateBitbucketServerConnectedRepositoriesAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                BatchCreateBitbucketServerConnectedRepositoriesResponse retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateGitHubEnterpriseConfig</summary>
        public void CreateGitHubEnterpriseConfigRequestObject()
        {
            // Snippet: CreateGitHubEnterpriseConfig(CreateGitHubEnterpriseConfigRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            CreateGitHubEnterpriseConfigRequest request = new CreateGitHubEnterpriseConfigRequest
            {
                Config = new GitHubEnterpriseConfig(),
                Parent = "",
                GheConfigId = "",
            };
            // Make the request
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> response = cloudBuildClient.CreateGitHubEnterpriseConfig(request);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateGitHubEnterpriseConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateGitHubEnterpriseConfigAsync</summary>
        public async Task CreateGitHubEnterpriseConfigRequestObjectAsync()
        {
            // Snippet: CreateGitHubEnterpriseConfigAsync(CreateGitHubEnterpriseConfigRequest, CallSettings)
            // Additional: CreateGitHubEnterpriseConfigAsync(CreateGitHubEnterpriseConfigRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            CreateGitHubEnterpriseConfigRequest request = new CreateGitHubEnterpriseConfigRequest
            {
                Config = new GitHubEnterpriseConfig(),
                Parent = "",
                GheConfigId = "",
            };
            // Make the request
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> response = await cloudBuildClient.CreateGitHubEnterpriseConfigAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateGitHubEnterpriseConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateGitHubEnterpriseConfig</summary>
        public void CreateGitHubEnterpriseConfig1()
        {
            // Snippet: CreateGitHubEnterpriseConfig(string, GitHubEnterpriseConfig, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "";
            GitHubEnterpriseConfig config = new GitHubEnterpriseConfig();
            // Make the request
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> response = cloudBuildClient.CreateGitHubEnterpriseConfig(parent, config);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateGitHubEnterpriseConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateGitHubEnterpriseConfigAsync</summary>
        public async Task CreateGitHubEnterpriseConfig1Async()
        {
            // Snippet: CreateGitHubEnterpriseConfigAsync(string, GitHubEnterpriseConfig, CallSettings)
            // Additional: CreateGitHubEnterpriseConfigAsync(string, GitHubEnterpriseConfig, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "";
            GitHubEnterpriseConfig config = new GitHubEnterpriseConfig();
            // Make the request
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> response = await cloudBuildClient.CreateGitHubEnterpriseConfigAsync(parent, config);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateGitHubEnterpriseConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateGitHubEnterpriseConfig</summary>
        public void CreateGitHubEnterpriseConfig2()
        {
            // Snippet: CreateGitHubEnterpriseConfig(string, GitHubEnterpriseConfig, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "";
            GitHubEnterpriseConfig config = new GitHubEnterpriseConfig();
            string gheConfigId = "";
            // Make the request
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> response = cloudBuildClient.CreateGitHubEnterpriseConfig(parent, config, gheConfigId);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateGitHubEnterpriseConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateGitHubEnterpriseConfigAsync</summary>
        public async Task CreateGitHubEnterpriseConfig2Async()
        {
            // Snippet: CreateGitHubEnterpriseConfigAsync(string, GitHubEnterpriseConfig, string, CallSettings)
            // Additional: CreateGitHubEnterpriseConfigAsync(string, GitHubEnterpriseConfig, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "";
            GitHubEnterpriseConfig config = new GitHubEnterpriseConfig();
            string gheConfigId = "";
            // Make the request
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> response = await cloudBuildClient.CreateGitHubEnterpriseConfigAsync(parent, config, gheConfigId);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, CreateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateGitHubEnterpriseConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateGitHubEnterpriseConfig</summary>
        public void UpdateGitHubEnterpriseConfigRequestObject()
        {
            // Snippet: UpdateGitHubEnterpriseConfig(UpdateGitHubEnterpriseConfigRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            UpdateGitHubEnterpriseConfigRequest request = new UpdateGitHubEnterpriseConfigRequest
            {
                GithubEnterpriseConfig = new GitHubEnterpriseConfig(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> response = cloudBuildClient.UpdateGitHubEnterpriseConfig(request);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceUpdateGitHubEnterpriseConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateGitHubEnterpriseConfigAsync</summary>
        public async Task UpdateGitHubEnterpriseConfigRequestObjectAsync()
        {
            // Snippet: UpdateGitHubEnterpriseConfigAsync(UpdateGitHubEnterpriseConfigRequest, CallSettings)
            // Additional: UpdateGitHubEnterpriseConfigAsync(UpdateGitHubEnterpriseConfigRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            UpdateGitHubEnterpriseConfigRequest request = new UpdateGitHubEnterpriseConfigRequest
            {
                GithubEnterpriseConfig = new GitHubEnterpriseConfig(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> response = await cloudBuildClient.UpdateGitHubEnterpriseConfigAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceUpdateGitHubEnterpriseConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateGitHubEnterpriseConfig</summary>
        public void UpdateGitHubEnterpriseConfig()
        {
            // Snippet: UpdateGitHubEnterpriseConfig(GitHubEnterpriseConfig, FieldMask, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            GitHubEnterpriseConfig githubEnterpriseConfig = new GitHubEnterpriseConfig();
            FieldMask updateMask = new FieldMask();
            // Make the request
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> response = cloudBuildClient.UpdateGitHubEnterpriseConfig(githubEnterpriseConfig, updateMask);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceUpdateGitHubEnterpriseConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateGitHubEnterpriseConfigAsync</summary>
        public async Task UpdateGitHubEnterpriseConfigAsync()
        {
            // Snippet: UpdateGitHubEnterpriseConfigAsync(GitHubEnterpriseConfig, FieldMask, CallSettings)
            // Additional: UpdateGitHubEnterpriseConfigAsync(GitHubEnterpriseConfig, FieldMask, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            GitHubEnterpriseConfig githubEnterpriseConfig = new GitHubEnterpriseConfig();
            FieldMask updateMask = new FieldMask();
            // Make the request
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> response = await cloudBuildClient.UpdateGitHubEnterpriseConfigAsync(githubEnterpriseConfig, updateMask);

            // Poll until the returned long-running operation is complete
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            GitHubEnterpriseConfig result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<GitHubEnterpriseConfig, UpdateGitHubEnterpriseConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceUpdateGitHubEnterpriseConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                GitHubEnterpriseConfig retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for GetGitHubEnterpriseConfig</summary>
        public void GetGitHubEnterpriseConfigRequestObject()
        {
            // Snippet: GetGitHubEnterpriseConfig(GetGitHubEnterpriseConfigRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            GetGitHubEnterpriseConfigRequest request = new GetGitHubEnterpriseConfigRequest { Name = "", };
            // Make the request
            GitHubEnterpriseConfig response = cloudBuildClient.GetGitHubEnterpriseConfig(request);
            // End snippet
        }

        /// <summary>Snippet for GetGitHubEnterpriseConfigAsync</summary>
        public async Task GetGitHubEnterpriseConfigRequestObjectAsync()
        {
            // Snippet: GetGitHubEnterpriseConfigAsync(GetGitHubEnterpriseConfigRequest, CallSettings)
            // Additional: GetGitHubEnterpriseConfigAsync(GetGitHubEnterpriseConfigRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            GetGitHubEnterpriseConfigRequest request = new GetGitHubEnterpriseConfigRequest { Name = "", };
            // Make the request
            GitHubEnterpriseConfig response = await cloudBuildClient.GetGitHubEnterpriseConfigAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetGitHubEnterpriseConfig</summary>
        public void GetGitHubEnterpriseConfig()
        {
            // Snippet: GetGitHubEnterpriseConfig(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "";
            // Make the request
            GitHubEnterpriseConfig response = cloudBuildClient.GetGitHubEnterpriseConfig(name);
            // End snippet
        }

        /// <summary>Snippet for GetGitHubEnterpriseConfigAsync</summary>
        public async Task GetGitHubEnterpriseConfigAsync()
        {
            // Snippet: GetGitHubEnterpriseConfigAsync(string, CallSettings)
            // Additional: GetGitHubEnterpriseConfigAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "";
            // Make the request
            GitHubEnterpriseConfig response = await cloudBuildClient.GetGitHubEnterpriseConfigAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListGitHubEnterpriseConfigs</summary>
        public void ListGitHubEnterpriseConfigsRequestObject()
        {
            // Snippet: ListGitHubEnterpriseConfigs(ListGithubEnterpriseConfigsRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ListGithubEnterpriseConfigsRequest request = new ListGithubEnterpriseConfigsRequest { Parent = "", };
            // Make the request
            ListGithubEnterpriseConfigsResponse response = cloudBuildClient.ListGitHubEnterpriseConfigs(request);
            // End snippet
        }

        /// <summary>Snippet for ListGitHubEnterpriseConfigsAsync</summary>
        public async Task ListGitHubEnterpriseConfigsRequestObjectAsync()
        {
            // Snippet: ListGitHubEnterpriseConfigsAsync(ListGithubEnterpriseConfigsRequest, CallSettings)
            // Additional: ListGitHubEnterpriseConfigsAsync(ListGithubEnterpriseConfigsRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ListGithubEnterpriseConfigsRequest request = new ListGithubEnterpriseConfigsRequest { Parent = "", };
            // Make the request
            ListGithubEnterpriseConfigsResponse response = await cloudBuildClient.ListGitHubEnterpriseConfigsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for ListGitHubEnterpriseConfigs</summary>
        public void ListGitHubEnterpriseConfigs()
        {
            // Snippet: ListGitHubEnterpriseConfigs(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "";
            // Make the request
            ListGithubEnterpriseConfigsResponse response = cloudBuildClient.ListGitHubEnterpriseConfigs(parent);
            // End snippet
        }

        /// <summary>Snippet for ListGitHubEnterpriseConfigsAsync</summary>
        public async Task ListGitHubEnterpriseConfigsAsync()
        {
            // Snippet: ListGitHubEnterpriseConfigsAsync(string, CallSettings)
            // Additional: ListGitHubEnterpriseConfigsAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "";
            // Make the request
            ListGithubEnterpriseConfigsResponse response = await cloudBuildClient.ListGitHubEnterpriseConfigsAsync(parent);
            // End snippet
        }

        /// <summary>Snippet for DeleteGitHubEnterpriseConfig</summary>
        public void DeleteGitHubEnterpriseConfigRequestObject()
        {
            // Snippet: DeleteGitHubEnterpriseConfig(DeleteGitHubEnterpriseConfigRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            DeleteGitHubEnterpriseConfigRequest request = new DeleteGitHubEnterpriseConfigRequest { Name = "", };
            // Make the request
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> response = cloudBuildClient.DeleteGitHubEnterpriseConfig(request);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceDeleteGitHubEnterpriseConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteGitHubEnterpriseConfigAsync</summary>
        public async Task DeleteGitHubEnterpriseConfigRequestObjectAsync()
        {
            // Snippet: DeleteGitHubEnterpriseConfigAsync(DeleteGitHubEnterpriseConfigRequest, CallSettings)
            // Additional: DeleteGitHubEnterpriseConfigAsync(DeleteGitHubEnterpriseConfigRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            DeleteGitHubEnterpriseConfigRequest request = new DeleteGitHubEnterpriseConfigRequest { Name = "", };
            // Make the request
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> response = await cloudBuildClient.DeleteGitHubEnterpriseConfigAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceDeleteGitHubEnterpriseConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteGitHubEnterpriseConfig</summary>
        public void DeleteGitHubEnterpriseConfig()
        {
            // Snippet: DeleteGitHubEnterpriseConfig(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "";
            // Make the request
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> response = cloudBuildClient.DeleteGitHubEnterpriseConfig(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceDeleteGitHubEnterpriseConfig(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteGitHubEnterpriseConfigAsync</summary>
        public async Task DeleteGitHubEnterpriseConfigAsync()
        {
            // Snippet: DeleteGitHubEnterpriseConfigAsync(string, CallSettings)
            // Additional: DeleteGitHubEnterpriseConfigAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "";
            // Make the request
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> response = await cloudBuildClient.DeleteGitHubEnterpriseConfigAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteGitHubEnterpriseConfigOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceDeleteGitHubEnterpriseConfigAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateWorkerPool</summary>
        public void CreateWorkerPoolRequestObject()
        {
            // Snippet: CreateWorkerPool(CreateWorkerPoolRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            CreateWorkerPoolRequest request = new CreateWorkerPoolRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                WorkerPool = new WorkerPool(),
                WorkerPoolId = "",
                ValidateOnly = false,
            };
            // Make the request
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> response = cloudBuildClient.CreateWorkerPool(request);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateWorkerPool(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateWorkerPoolAsync</summary>
        public async Task CreateWorkerPoolRequestObjectAsync()
        {
            // Snippet: CreateWorkerPoolAsync(CreateWorkerPoolRequest, CallSettings)
            // Additional: CreateWorkerPoolAsync(CreateWorkerPoolRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            CreateWorkerPoolRequest request = new CreateWorkerPoolRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                WorkerPool = new WorkerPool(),
                WorkerPoolId = "",
                ValidateOnly = false,
            };
            // Make the request
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> response = await cloudBuildClient.CreateWorkerPoolAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateWorkerPoolAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateWorkerPool</summary>
        public void CreateWorkerPool()
        {
            // Snippet: CreateWorkerPool(string, WorkerPool, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            WorkerPool workerPool = new WorkerPool();
            string workerPoolId = "";
            // Make the request
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> response = cloudBuildClient.CreateWorkerPool(parent, workerPool, workerPoolId);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateWorkerPool(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateWorkerPoolAsync</summary>
        public async Task CreateWorkerPoolAsync()
        {
            // Snippet: CreateWorkerPoolAsync(string, WorkerPool, string, CallSettings)
            // Additional: CreateWorkerPoolAsync(string, WorkerPool, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            WorkerPool workerPool = new WorkerPool();
            string workerPoolId = "";
            // Make the request
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> response = await cloudBuildClient.CreateWorkerPoolAsync(parent, workerPool, workerPoolId);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateWorkerPoolAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateWorkerPool</summary>
        public void CreateWorkerPoolResourceNames()
        {
            // Snippet: CreateWorkerPool(LocationName, WorkerPool, string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            WorkerPool workerPool = new WorkerPool();
            string workerPoolId = "";
            // Make the request
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> response = cloudBuildClient.CreateWorkerPool(parent, workerPool, workerPoolId);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceCreateWorkerPool(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateWorkerPoolAsync</summary>
        public async Task CreateWorkerPoolResourceNamesAsync()
        {
            // Snippet: CreateWorkerPoolAsync(LocationName, WorkerPool, string, CallSettings)
            // Additional: CreateWorkerPoolAsync(LocationName, WorkerPool, string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            WorkerPool workerPool = new WorkerPool();
            string workerPoolId = "";
            // Make the request
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> response = await cloudBuildClient.CreateWorkerPoolAsync(parent, workerPool, workerPoolId);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, CreateWorkerPoolOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceCreateWorkerPoolAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for GetWorkerPool</summary>
        public void GetWorkerPoolRequestObject()
        {
            // Snippet: GetWorkerPool(GetWorkerPoolRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            GetWorkerPoolRequest request = new GetWorkerPoolRequest
            {
                WorkerPoolName = WorkerPoolName.FromProjectLocationWorkerPool("[PROJECT]", "[LOCATION]", "[WORKER_POOL]"),
            };
            // Make the request
            WorkerPool response = cloudBuildClient.GetWorkerPool(request);
            // End snippet
        }

        /// <summary>Snippet for GetWorkerPoolAsync</summary>
        public async Task GetWorkerPoolRequestObjectAsync()
        {
            // Snippet: GetWorkerPoolAsync(GetWorkerPoolRequest, CallSettings)
            // Additional: GetWorkerPoolAsync(GetWorkerPoolRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            GetWorkerPoolRequest request = new GetWorkerPoolRequest
            {
                WorkerPoolName = WorkerPoolName.FromProjectLocationWorkerPool("[PROJECT]", "[LOCATION]", "[WORKER_POOL]"),
            };
            // Make the request
            WorkerPool response = await cloudBuildClient.GetWorkerPoolAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetWorkerPool</summary>
        public void GetWorkerPool()
        {
            // Snippet: GetWorkerPool(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/workerPools/[WORKER_POOL]";
            // Make the request
            WorkerPool response = cloudBuildClient.GetWorkerPool(name);
            // End snippet
        }

        /// <summary>Snippet for GetWorkerPoolAsync</summary>
        public async Task GetWorkerPoolAsync()
        {
            // Snippet: GetWorkerPoolAsync(string, CallSettings)
            // Additional: GetWorkerPoolAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/workerPools/[WORKER_POOL]";
            // Make the request
            WorkerPool response = await cloudBuildClient.GetWorkerPoolAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetWorkerPool</summary>
        public void GetWorkerPoolResourceNames()
        {
            // Snippet: GetWorkerPool(WorkerPoolName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            WorkerPoolName name = WorkerPoolName.FromProjectLocationWorkerPool("[PROJECT]", "[LOCATION]", "[WORKER_POOL]");
            // Make the request
            WorkerPool response = cloudBuildClient.GetWorkerPool(name);
            // End snippet
        }

        /// <summary>Snippet for GetWorkerPoolAsync</summary>
        public async Task GetWorkerPoolResourceNamesAsync()
        {
            // Snippet: GetWorkerPoolAsync(WorkerPoolName, CallSettings)
            // Additional: GetWorkerPoolAsync(WorkerPoolName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            WorkerPoolName name = WorkerPoolName.FromProjectLocationWorkerPool("[PROJECT]", "[LOCATION]", "[WORKER_POOL]");
            // Make the request
            WorkerPool response = await cloudBuildClient.GetWorkerPoolAsync(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteWorkerPool</summary>
        public void DeleteWorkerPoolRequestObject()
        {
            // Snippet: DeleteWorkerPool(DeleteWorkerPoolRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            DeleteWorkerPoolRequest request = new DeleteWorkerPoolRequest
            {
                WorkerPoolName = WorkerPoolName.FromProjectLocationWorkerPool("[PROJECT]", "[LOCATION]", "[WORKER_POOL]"),
                Etag = "",
                AllowMissing = false,
                ValidateOnly = false,
            };
            // Make the request
            Operation<Empty, DeleteWorkerPoolOperationMetadata> response = cloudBuildClient.DeleteWorkerPool(request);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteWorkerPoolOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteWorkerPoolOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceDeleteWorkerPool(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteWorkerPoolAsync</summary>
        public async Task DeleteWorkerPoolRequestObjectAsync()
        {
            // Snippet: DeleteWorkerPoolAsync(DeleteWorkerPoolRequest, CallSettings)
            // Additional: DeleteWorkerPoolAsync(DeleteWorkerPoolRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            DeleteWorkerPoolRequest request = new DeleteWorkerPoolRequest
            {
                WorkerPoolName = WorkerPoolName.FromProjectLocationWorkerPool("[PROJECT]", "[LOCATION]", "[WORKER_POOL]"),
                Etag = "",
                AllowMissing = false,
                ValidateOnly = false,
            };
            // Make the request
            Operation<Empty, DeleteWorkerPoolOperationMetadata> response = await cloudBuildClient.DeleteWorkerPoolAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteWorkerPoolOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteWorkerPoolOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceDeleteWorkerPoolAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteWorkerPool</summary>
        public void DeleteWorkerPool()
        {
            // Snippet: DeleteWorkerPool(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/workerPools/[WORKER_POOL]";
            // Make the request
            Operation<Empty, DeleteWorkerPoolOperationMetadata> response = cloudBuildClient.DeleteWorkerPool(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteWorkerPoolOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteWorkerPoolOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceDeleteWorkerPool(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteWorkerPoolAsync</summary>
        public async Task DeleteWorkerPoolAsync()
        {
            // Snippet: DeleteWorkerPoolAsync(string, CallSettings)
            // Additional: DeleteWorkerPoolAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/workerPools/[WORKER_POOL]";
            // Make the request
            Operation<Empty, DeleteWorkerPoolOperationMetadata> response = await cloudBuildClient.DeleteWorkerPoolAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteWorkerPoolOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteWorkerPoolOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceDeleteWorkerPoolAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteWorkerPool</summary>
        public void DeleteWorkerPoolResourceNames()
        {
            // Snippet: DeleteWorkerPool(WorkerPoolName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            WorkerPoolName name = WorkerPoolName.FromProjectLocationWorkerPool("[PROJECT]", "[LOCATION]", "[WORKER_POOL]");
            // Make the request
            Operation<Empty, DeleteWorkerPoolOperationMetadata> response = cloudBuildClient.DeleteWorkerPool(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteWorkerPoolOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteWorkerPoolOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceDeleteWorkerPool(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteWorkerPoolAsync</summary>
        public async Task DeleteWorkerPoolResourceNamesAsync()
        {
            // Snippet: DeleteWorkerPoolAsync(WorkerPoolName, CallSettings)
            // Additional: DeleteWorkerPoolAsync(WorkerPoolName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            WorkerPoolName name = WorkerPoolName.FromProjectLocationWorkerPool("[PROJECT]", "[LOCATION]", "[WORKER_POOL]");
            // Make the request
            Operation<Empty, DeleteWorkerPoolOperationMetadata> response = await cloudBuildClient.DeleteWorkerPoolAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteWorkerPoolOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteWorkerPoolOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceDeleteWorkerPoolAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateWorkerPool</summary>
        public void UpdateWorkerPoolRequestObject()
        {
            // Snippet: UpdateWorkerPool(UpdateWorkerPoolRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            UpdateWorkerPoolRequest request = new UpdateWorkerPoolRequest
            {
                WorkerPool = new WorkerPool(),
                UpdateMask = new FieldMask(),
                ValidateOnly = false,
            };
            // Make the request
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> response = cloudBuildClient.UpdateWorkerPool(request);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceUpdateWorkerPool(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateWorkerPoolAsync</summary>
        public async Task UpdateWorkerPoolRequestObjectAsync()
        {
            // Snippet: UpdateWorkerPoolAsync(UpdateWorkerPoolRequest, CallSettings)
            // Additional: UpdateWorkerPoolAsync(UpdateWorkerPoolRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            UpdateWorkerPoolRequest request = new UpdateWorkerPoolRequest
            {
                WorkerPool = new WorkerPool(),
                UpdateMask = new FieldMask(),
                ValidateOnly = false,
            };
            // Make the request
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> response = await cloudBuildClient.UpdateWorkerPoolAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceUpdateWorkerPoolAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateWorkerPool</summary>
        public void UpdateWorkerPool()
        {
            // Snippet: UpdateWorkerPool(WorkerPool, FieldMask, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            WorkerPool workerPool = new WorkerPool();
            FieldMask updateMask = new FieldMask();
            // Make the request
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> response = cloudBuildClient.UpdateWorkerPool(workerPool, updateMask);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> retrievedResponse = cloudBuildClient.PollOnceUpdateWorkerPool(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateWorkerPoolAsync</summary>
        public async Task UpdateWorkerPoolAsync()
        {
            // Snippet: UpdateWorkerPoolAsync(WorkerPool, FieldMask, CallSettings)
            // Additional: UpdateWorkerPoolAsync(WorkerPool, FieldMask, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            WorkerPool workerPool = new WorkerPool();
            FieldMask updateMask = new FieldMask();
            // Make the request
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> response = await cloudBuildClient.UpdateWorkerPoolAsync(workerPool, updateMask);

            // Poll until the returned long-running operation is complete
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            WorkerPool result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<WorkerPool, UpdateWorkerPoolOperationMetadata> retrievedResponse = await cloudBuildClient.PollOnceUpdateWorkerPoolAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                WorkerPool retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for ListWorkerPools</summary>
        public void ListWorkerPoolsRequestObject()
        {
            // Snippet: ListWorkerPools(ListWorkerPoolsRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            ListWorkerPoolsRequest request = new ListWorkerPoolsRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            PagedEnumerable<ListWorkerPoolsResponse, WorkerPool> response = cloudBuildClient.ListWorkerPools(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (WorkerPool item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListWorkerPoolsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (WorkerPool item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<WorkerPool> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (WorkerPool item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListWorkerPoolsAsync</summary>
        public async Task ListWorkerPoolsRequestObjectAsync()
        {
            // Snippet: ListWorkerPoolsAsync(ListWorkerPoolsRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            ListWorkerPoolsRequest request = new ListWorkerPoolsRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            PagedAsyncEnumerable<ListWorkerPoolsResponse, WorkerPool> response = cloudBuildClient.ListWorkerPoolsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (WorkerPool item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListWorkerPoolsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (WorkerPool item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<WorkerPool> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (WorkerPool item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListWorkerPools</summary>
        public void ListWorkerPools()
        {
            // Snippet: ListWorkerPools(string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedEnumerable<ListWorkerPoolsResponse, WorkerPool> response = cloudBuildClient.ListWorkerPools(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (WorkerPool item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListWorkerPoolsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (WorkerPool item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<WorkerPool> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (WorkerPool item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListWorkerPoolsAsync</summary>
        public async Task ListWorkerPoolsAsync()
        {
            // Snippet: ListWorkerPoolsAsync(string, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedAsyncEnumerable<ListWorkerPoolsResponse, WorkerPool> response = cloudBuildClient.ListWorkerPoolsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (WorkerPool item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListWorkerPoolsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (WorkerPool item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<WorkerPool> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (WorkerPool item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListWorkerPools</summary>
        public void ListWorkerPoolsResourceNames()
        {
            // Snippet: ListWorkerPools(LocationName, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedEnumerable<ListWorkerPoolsResponse, WorkerPool> response = cloudBuildClient.ListWorkerPools(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (WorkerPool item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListWorkerPoolsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (WorkerPool item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<WorkerPool> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (WorkerPool item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListWorkerPoolsAsync</summary>
        public async Task ListWorkerPoolsResourceNamesAsync()
        {
            // Snippet: ListWorkerPoolsAsync(LocationName, string, int?, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedAsyncEnumerable<ListWorkerPoolsResponse, WorkerPool> response = cloudBuildClient.ListWorkerPoolsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (WorkerPool item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListWorkerPoolsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (WorkerPool item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<WorkerPool> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (WorkerPool item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for GetDefaultServiceAccount</summary>
        public void GetDefaultServiceAccountRequestObject()
        {
            // Snippet: GetDefaultServiceAccount(GetDefaultServiceAccountRequest, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            GetDefaultServiceAccountRequest request = new GetDefaultServiceAccountRequest
            {
                DefaultServiceAccountName = DefaultServiceAccountName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            DefaultServiceAccount response = cloudBuildClient.GetDefaultServiceAccount(request);
            // End snippet
        }

        /// <summary>Snippet for GetDefaultServiceAccountAsync</summary>
        public async Task GetDefaultServiceAccountRequestObjectAsync()
        {
            // Snippet: GetDefaultServiceAccountAsync(GetDefaultServiceAccountRequest, CallSettings)
            // Additional: GetDefaultServiceAccountAsync(GetDefaultServiceAccountRequest, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            GetDefaultServiceAccountRequest request = new GetDefaultServiceAccountRequest
            {
                DefaultServiceAccountName = DefaultServiceAccountName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            DefaultServiceAccount response = await cloudBuildClient.GetDefaultServiceAccountAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetDefaultServiceAccount</summary>
        public void GetDefaultServiceAccount()
        {
            // Snippet: GetDefaultServiceAccount(string, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/defaultServiceAccount";
            // Make the request
            DefaultServiceAccount response = cloudBuildClient.GetDefaultServiceAccount(name);
            // End snippet
        }

        /// <summary>Snippet for GetDefaultServiceAccountAsync</summary>
        public async Task GetDefaultServiceAccountAsync()
        {
            // Snippet: GetDefaultServiceAccountAsync(string, CallSettings)
            // Additional: GetDefaultServiceAccountAsync(string, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/defaultServiceAccount";
            // Make the request
            DefaultServiceAccount response = await cloudBuildClient.GetDefaultServiceAccountAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetDefaultServiceAccount</summary>
        public void GetDefaultServiceAccountResourceNames()
        {
            // Snippet: GetDefaultServiceAccount(DefaultServiceAccountName, CallSettings)
            // Create client
            CloudBuildClient cloudBuildClient = CloudBuildClient.Create();
            // Initialize request argument(s)
            DefaultServiceAccountName name = DefaultServiceAccountName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            DefaultServiceAccount response = cloudBuildClient.GetDefaultServiceAccount(name);
            // End snippet
        }

        /// <summary>Snippet for GetDefaultServiceAccountAsync</summary>
        public async Task GetDefaultServiceAccountResourceNamesAsync()
        {
            // Snippet: GetDefaultServiceAccountAsync(DefaultServiceAccountName, CallSettings)
            // Additional: GetDefaultServiceAccountAsync(DefaultServiceAccountName, CancellationToken)
            // Create client
            CloudBuildClient cloudBuildClient = await CloudBuildClient.CreateAsync();
            // Initialize request argument(s)
            DefaultServiceAccountName name = DefaultServiceAccountName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            DefaultServiceAccount response = await cloudBuildClient.GetDefaultServiceAccountAsync(name);
            // End snippet
        }
    }
}
