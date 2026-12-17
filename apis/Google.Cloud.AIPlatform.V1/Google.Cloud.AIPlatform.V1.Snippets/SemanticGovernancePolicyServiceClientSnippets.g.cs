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
    using Google.Cloud.AIPlatform.V1;
    using Google.LongRunning;
    using Google.Protobuf.WellKnownTypes;
    using System;
    using System.Threading.Tasks;

    /// <summary>Generated snippets.</summary>
    public sealed class AllGeneratedSemanticGovernancePolicyServiceClientSnippets
    {
        /// <summary>Snippet for CreateSemanticGovernancePolicy</summary>
        public void CreateSemanticGovernancePolicyRequestObject()
        {
            // Snippet: CreateSemanticGovernancePolicy(CreateSemanticGovernancePolicyRequest, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            CreateSemanticGovernancePolicyRequest request = new CreateSemanticGovernancePolicyRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                SemanticGovernancePolicy = new SemanticGovernancePolicy(),
                SemanticGovernancePolicyId = "",
                IgnoreConflicts = false,
            };
            // Make the request
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> response = semanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicy(request);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> retrievedResponse = semanticGovernancePolicyServiceClient.PollOnceCreateSemanticGovernancePolicy(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSemanticGovernancePolicyAsync</summary>
        public async Task CreateSemanticGovernancePolicyRequestObjectAsync()
        {
            // Snippet: CreateSemanticGovernancePolicyAsync(CreateSemanticGovernancePolicyRequest, CallSettings)
            // Additional: CreateSemanticGovernancePolicyAsync(CreateSemanticGovernancePolicyRequest, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            CreateSemanticGovernancePolicyRequest request = new CreateSemanticGovernancePolicyRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                SemanticGovernancePolicy = new SemanticGovernancePolicy(),
                SemanticGovernancePolicyId = "",
                IgnoreConflicts = false,
            };
            // Make the request
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> response = await semanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicyAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> retrievedResponse = await semanticGovernancePolicyServiceClient.PollOnceCreateSemanticGovernancePolicyAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSemanticGovernancePolicy</summary>
        public void CreateSemanticGovernancePolicy()
        {
            // Snippet: CreateSemanticGovernancePolicy(string, SemanticGovernancePolicy, string, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            SemanticGovernancePolicy semanticGovernancePolicy = new SemanticGovernancePolicy();
            string semanticGovernancePolicyId = "";
            // Make the request
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> response = semanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicy(parent, semanticGovernancePolicy, semanticGovernancePolicyId);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> retrievedResponse = semanticGovernancePolicyServiceClient.PollOnceCreateSemanticGovernancePolicy(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSemanticGovernancePolicyAsync</summary>
        public async Task CreateSemanticGovernancePolicyAsync()
        {
            // Snippet: CreateSemanticGovernancePolicyAsync(string, SemanticGovernancePolicy, string, CallSettings)
            // Additional: CreateSemanticGovernancePolicyAsync(string, SemanticGovernancePolicy, string, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            SemanticGovernancePolicy semanticGovernancePolicy = new SemanticGovernancePolicy();
            string semanticGovernancePolicyId = "";
            // Make the request
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> response = await semanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicyAsync(parent, semanticGovernancePolicy, semanticGovernancePolicyId);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> retrievedResponse = await semanticGovernancePolicyServiceClient.PollOnceCreateSemanticGovernancePolicyAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSemanticGovernancePolicy</summary>
        public void CreateSemanticGovernancePolicyResourceNames()
        {
            // Snippet: CreateSemanticGovernancePolicy(LocationName, SemanticGovernancePolicy, string, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            SemanticGovernancePolicy semanticGovernancePolicy = new SemanticGovernancePolicy();
            string semanticGovernancePolicyId = "";
            // Make the request
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> response = semanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicy(parent, semanticGovernancePolicy, semanticGovernancePolicyId);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> retrievedResponse = semanticGovernancePolicyServiceClient.PollOnceCreateSemanticGovernancePolicy(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSemanticGovernancePolicyAsync</summary>
        public async Task CreateSemanticGovernancePolicyResourceNamesAsync()
        {
            // Snippet: CreateSemanticGovernancePolicyAsync(LocationName, SemanticGovernancePolicy, string, CallSettings)
            // Additional: CreateSemanticGovernancePolicyAsync(LocationName, SemanticGovernancePolicy, string, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            SemanticGovernancePolicy semanticGovernancePolicy = new SemanticGovernancePolicy();
            string semanticGovernancePolicyId = "";
            // Make the request
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> response = await semanticGovernancePolicyServiceClient.CreateSemanticGovernancePolicyAsync(parent, semanticGovernancePolicy, semanticGovernancePolicyId);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, CreateSemanticGovernancePolicyOperationMetadata> retrievedResponse = await semanticGovernancePolicyServiceClient.PollOnceCreateSemanticGovernancePolicyAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for GetSemanticGovernancePolicy</summary>
        public void GetSemanticGovernancePolicyRequestObject()
        {
            // Snippet: GetSemanticGovernancePolicy(GetSemanticGovernancePolicyRequest, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            GetSemanticGovernancePolicyRequest request = new GetSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicyName = SemanticGovernancePolicyName.FromProjectLocationSemanticGovernancePolicy("[PROJECT]", "[LOCATION]", "[SEMANTIC_GOVERNANCE_POLICY]"),
            };
            // Make the request
            SemanticGovernancePolicy response = semanticGovernancePolicyServiceClient.GetSemanticGovernancePolicy(request);
            // End snippet
        }

        /// <summary>Snippet for GetSemanticGovernancePolicyAsync</summary>
        public async Task GetSemanticGovernancePolicyRequestObjectAsync()
        {
            // Snippet: GetSemanticGovernancePolicyAsync(GetSemanticGovernancePolicyRequest, CallSettings)
            // Additional: GetSemanticGovernancePolicyAsync(GetSemanticGovernancePolicyRequest, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            GetSemanticGovernancePolicyRequest request = new GetSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicyName = SemanticGovernancePolicyName.FromProjectLocationSemanticGovernancePolicy("[PROJECT]", "[LOCATION]", "[SEMANTIC_GOVERNANCE_POLICY]"),
            };
            // Make the request
            SemanticGovernancePolicy response = await semanticGovernancePolicyServiceClient.GetSemanticGovernancePolicyAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetSemanticGovernancePolicy</summary>
        public void GetSemanticGovernancePolicy()
        {
            // Snippet: GetSemanticGovernancePolicy(string, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/semanticGovernancePolicies/[SEMANTIC_GOVERNANCE_POLICY]";
            // Make the request
            SemanticGovernancePolicy response = semanticGovernancePolicyServiceClient.GetSemanticGovernancePolicy(name);
            // End snippet
        }

        /// <summary>Snippet for GetSemanticGovernancePolicyAsync</summary>
        public async Task GetSemanticGovernancePolicyAsync()
        {
            // Snippet: GetSemanticGovernancePolicyAsync(string, CallSettings)
            // Additional: GetSemanticGovernancePolicyAsync(string, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/semanticGovernancePolicies/[SEMANTIC_GOVERNANCE_POLICY]";
            // Make the request
            SemanticGovernancePolicy response = await semanticGovernancePolicyServiceClient.GetSemanticGovernancePolicyAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetSemanticGovernancePolicy</summary>
        public void GetSemanticGovernancePolicyResourceNames()
        {
            // Snippet: GetSemanticGovernancePolicy(SemanticGovernancePolicyName, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            SemanticGovernancePolicyName name = SemanticGovernancePolicyName.FromProjectLocationSemanticGovernancePolicy("[PROJECT]", "[LOCATION]", "[SEMANTIC_GOVERNANCE_POLICY]");
            // Make the request
            SemanticGovernancePolicy response = semanticGovernancePolicyServiceClient.GetSemanticGovernancePolicy(name);
            // End snippet
        }

        /// <summary>Snippet for GetSemanticGovernancePolicyAsync</summary>
        public async Task GetSemanticGovernancePolicyResourceNamesAsync()
        {
            // Snippet: GetSemanticGovernancePolicyAsync(SemanticGovernancePolicyName, CallSettings)
            // Additional: GetSemanticGovernancePolicyAsync(SemanticGovernancePolicyName, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            SemanticGovernancePolicyName name = SemanticGovernancePolicyName.FromProjectLocationSemanticGovernancePolicy("[PROJECT]", "[LOCATION]", "[SEMANTIC_GOVERNANCE_POLICY]");
            // Make the request
            SemanticGovernancePolicy response = await semanticGovernancePolicyServiceClient.GetSemanticGovernancePolicyAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListSemanticGovernancePolicies</summary>
        public void ListSemanticGovernancePoliciesRequestObject()
        {
            // Snippet: ListSemanticGovernancePolicies(ListSemanticGovernancePoliciesRequest, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            ListSemanticGovernancePoliciesRequest request = new ListSemanticGovernancePoliciesRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            PagedEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> response = semanticGovernancePolicyServiceClient.ListSemanticGovernancePolicies(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SemanticGovernancePolicy item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListSemanticGovernancePoliciesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SemanticGovernancePolicy item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SemanticGovernancePolicy> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SemanticGovernancePolicy item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSemanticGovernancePoliciesAsync</summary>
        public async Task ListSemanticGovernancePoliciesRequestObjectAsync()
        {
            // Snippet: ListSemanticGovernancePoliciesAsync(ListSemanticGovernancePoliciesRequest, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            ListSemanticGovernancePoliciesRequest request = new ListSemanticGovernancePoliciesRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
            };
            // Make the request
            PagedAsyncEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> response = semanticGovernancePolicyServiceClient.ListSemanticGovernancePoliciesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SemanticGovernancePolicy item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListSemanticGovernancePoliciesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SemanticGovernancePolicy item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SemanticGovernancePolicy> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SemanticGovernancePolicy item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSemanticGovernancePolicies</summary>
        public void ListSemanticGovernancePolicies()
        {
            // Snippet: ListSemanticGovernancePolicies(string, string, int?, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> response = semanticGovernancePolicyServiceClient.ListSemanticGovernancePolicies(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SemanticGovernancePolicy item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListSemanticGovernancePoliciesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SemanticGovernancePolicy item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SemanticGovernancePolicy> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SemanticGovernancePolicy item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSemanticGovernancePoliciesAsync</summary>
        public async Task ListSemanticGovernancePoliciesAsync()
        {
            // Snippet: ListSemanticGovernancePoliciesAsync(string, string, int?, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedAsyncEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> response = semanticGovernancePolicyServiceClient.ListSemanticGovernancePoliciesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SemanticGovernancePolicy item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListSemanticGovernancePoliciesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SemanticGovernancePolicy item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SemanticGovernancePolicy> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SemanticGovernancePolicy item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSemanticGovernancePolicies</summary>
        public void ListSemanticGovernancePoliciesResourceNames()
        {
            // Snippet: ListSemanticGovernancePolicies(LocationName, string, int?, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> response = semanticGovernancePolicyServiceClient.ListSemanticGovernancePolicies(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SemanticGovernancePolicy item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListSemanticGovernancePoliciesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SemanticGovernancePolicy item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SemanticGovernancePolicy> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SemanticGovernancePolicy item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSemanticGovernancePoliciesAsync</summary>
        public async Task ListSemanticGovernancePoliciesResourceNamesAsync()
        {
            // Snippet: ListSemanticGovernancePoliciesAsync(LocationName, string, int?, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedAsyncEnumerable<ListSemanticGovernancePoliciesResponse, SemanticGovernancePolicy> response = semanticGovernancePolicyServiceClient.ListSemanticGovernancePoliciesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SemanticGovernancePolicy item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListSemanticGovernancePoliciesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (SemanticGovernancePolicy item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<SemanticGovernancePolicy> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (SemanticGovernancePolicy item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for UpdateSemanticGovernancePolicy</summary>
        public void UpdateSemanticGovernancePolicyRequestObject()
        {
            // Snippet: UpdateSemanticGovernancePolicy(UpdateSemanticGovernancePolicyRequest, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            UpdateSemanticGovernancePolicyRequest request = new UpdateSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicy = new SemanticGovernancePolicy(),
                UpdateMask = new FieldMask(),
                IgnoreConflicts = false,
            };
            // Make the request
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> response = semanticGovernancePolicyServiceClient.UpdateSemanticGovernancePolicy(request);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> retrievedResponse = semanticGovernancePolicyServiceClient.PollOnceUpdateSemanticGovernancePolicy(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateSemanticGovernancePolicyAsync</summary>
        public async Task UpdateSemanticGovernancePolicyRequestObjectAsync()
        {
            // Snippet: UpdateSemanticGovernancePolicyAsync(UpdateSemanticGovernancePolicyRequest, CallSettings)
            // Additional: UpdateSemanticGovernancePolicyAsync(UpdateSemanticGovernancePolicyRequest, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            UpdateSemanticGovernancePolicyRequest request = new UpdateSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicy = new SemanticGovernancePolicy(),
                UpdateMask = new FieldMask(),
                IgnoreConflicts = false,
            };
            // Make the request
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> response = await semanticGovernancePolicyServiceClient.UpdateSemanticGovernancePolicyAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> retrievedResponse = await semanticGovernancePolicyServiceClient.PollOnceUpdateSemanticGovernancePolicyAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateSemanticGovernancePolicy</summary>
        public void UpdateSemanticGovernancePolicy()
        {
            // Snippet: UpdateSemanticGovernancePolicy(SemanticGovernancePolicy, FieldMask, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            SemanticGovernancePolicy semanticGovernancePolicy = new SemanticGovernancePolicy();
            FieldMask updateMask = new FieldMask();
            // Make the request
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> response = semanticGovernancePolicyServiceClient.UpdateSemanticGovernancePolicy(semanticGovernancePolicy, updateMask);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> retrievedResponse = semanticGovernancePolicyServiceClient.PollOnceUpdateSemanticGovernancePolicy(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for UpdateSemanticGovernancePolicyAsync</summary>
        public async Task UpdateSemanticGovernancePolicyAsync()
        {
            // Snippet: UpdateSemanticGovernancePolicyAsync(SemanticGovernancePolicy, FieldMask, CallSettings)
            // Additional: UpdateSemanticGovernancePolicyAsync(SemanticGovernancePolicy, FieldMask, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            SemanticGovernancePolicy semanticGovernancePolicy = new SemanticGovernancePolicy();
            FieldMask updateMask = new FieldMask();
            // Make the request
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> response = await semanticGovernancePolicyServiceClient.UpdateSemanticGovernancePolicyAsync(semanticGovernancePolicy, updateMask);

            // Poll until the returned long-running operation is complete
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            SemanticGovernancePolicy result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<SemanticGovernancePolicy, UpdateSemanticGovernancePolicyOperationMetadata> retrievedResponse = await semanticGovernancePolicyServiceClient.PollOnceUpdateSemanticGovernancePolicyAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                SemanticGovernancePolicy retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSemanticGovernancePolicy</summary>
        public void DeleteSemanticGovernancePolicyRequestObject()
        {
            // Snippet: DeleteSemanticGovernancePolicy(DeleteSemanticGovernancePolicyRequest, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            DeleteSemanticGovernancePolicyRequest request = new DeleteSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicyName = SemanticGovernancePolicyName.FromProjectLocationSemanticGovernancePolicy("[PROJECT]", "[LOCATION]", "[SEMANTIC_GOVERNANCE_POLICY]"),
                Etag = "",
            };
            // Make the request
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> response = semanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicy(request);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> retrievedResponse = semanticGovernancePolicyServiceClient.PollOnceDeleteSemanticGovernancePolicy(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSemanticGovernancePolicyAsync</summary>
        public async Task DeleteSemanticGovernancePolicyRequestObjectAsync()
        {
            // Snippet: DeleteSemanticGovernancePolicyAsync(DeleteSemanticGovernancePolicyRequest, CallSettings)
            // Additional: DeleteSemanticGovernancePolicyAsync(DeleteSemanticGovernancePolicyRequest, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            DeleteSemanticGovernancePolicyRequest request = new DeleteSemanticGovernancePolicyRequest
            {
                SemanticGovernancePolicyName = SemanticGovernancePolicyName.FromProjectLocationSemanticGovernancePolicy("[PROJECT]", "[LOCATION]", "[SEMANTIC_GOVERNANCE_POLICY]"),
                Etag = "",
            };
            // Make the request
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> response = await semanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicyAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> retrievedResponse = await semanticGovernancePolicyServiceClient.PollOnceDeleteSemanticGovernancePolicyAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSemanticGovernancePolicy</summary>
        public void DeleteSemanticGovernancePolicy()
        {
            // Snippet: DeleteSemanticGovernancePolicy(string, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/semanticGovernancePolicies/[SEMANTIC_GOVERNANCE_POLICY]";
            // Make the request
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> response = semanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicy(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> retrievedResponse = semanticGovernancePolicyServiceClient.PollOnceDeleteSemanticGovernancePolicy(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSemanticGovernancePolicyAsync</summary>
        public async Task DeleteSemanticGovernancePolicyAsync()
        {
            // Snippet: DeleteSemanticGovernancePolicyAsync(string, CallSettings)
            // Additional: DeleteSemanticGovernancePolicyAsync(string, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/semanticGovernancePolicies/[SEMANTIC_GOVERNANCE_POLICY]";
            // Make the request
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> response = await semanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicyAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> retrievedResponse = await semanticGovernancePolicyServiceClient.PollOnceDeleteSemanticGovernancePolicyAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSemanticGovernancePolicy</summary>
        public void DeleteSemanticGovernancePolicyResourceNames()
        {
            // Snippet: DeleteSemanticGovernancePolicy(SemanticGovernancePolicyName, CallSettings)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = SemanticGovernancePolicyServiceClient.Create();
            // Initialize request argument(s)
            SemanticGovernancePolicyName name = SemanticGovernancePolicyName.FromProjectLocationSemanticGovernancePolicy("[PROJECT]", "[LOCATION]", "[SEMANTIC_GOVERNANCE_POLICY]");
            // Make the request
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> response = semanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicy(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> retrievedResponse = semanticGovernancePolicyServiceClient.PollOnceDeleteSemanticGovernancePolicy(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSemanticGovernancePolicyAsync</summary>
        public async Task DeleteSemanticGovernancePolicyResourceNamesAsync()
        {
            // Snippet: DeleteSemanticGovernancePolicyAsync(SemanticGovernancePolicyName, CallSettings)
            // Additional: DeleteSemanticGovernancePolicyAsync(SemanticGovernancePolicyName, CancellationToken)
            // Create client
            SemanticGovernancePolicyServiceClient semanticGovernancePolicyServiceClient = await SemanticGovernancePolicyServiceClient.CreateAsync();
            // Initialize request argument(s)
            SemanticGovernancePolicyName name = SemanticGovernancePolicyName.FromProjectLocationSemanticGovernancePolicy("[PROJECT]", "[LOCATION]", "[SEMANTIC_GOVERNANCE_POLICY]");
            // Make the request
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> response = await semanticGovernancePolicyServiceClient.DeleteSemanticGovernancePolicyAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Empty result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Empty, DeleteSemanticGovernancePolicyOperationMetadata> retrievedResponse = await semanticGovernancePolicyServiceClient.PollOnceDeleteSemanticGovernancePolicyAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Empty retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }
    }
}
