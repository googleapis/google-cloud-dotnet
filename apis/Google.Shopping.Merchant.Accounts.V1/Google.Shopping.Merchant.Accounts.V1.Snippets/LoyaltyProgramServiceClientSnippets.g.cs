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
    using Google.Protobuf.WellKnownTypes;
    using Google.Shopping.Merchant.Accounts.V1;
    using System;
    using System.Threading.Tasks;

    /// <summary>Generated snippets.</summary>
    public sealed class AllGeneratedLoyaltyProgramServiceClientSnippets
    {
        /// <summary>Snippet for CreateLoyaltyProgram</summary>
        public void CreateLoyaltyProgramRequestObject()
        {
            // Snippet: CreateLoyaltyProgram(CreateLoyaltyProgramRequest, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            CreateLoyaltyProgramRequest request = new CreateLoyaltyProgramRequest
            {
                ParentAsProgramName = ProgramName.FromAccountProgram("[ACCOUNT]", "[PROGRAM]"),
                ProgramLabel = "",
                LoyaltyProgram = new LoyaltyProgram(),
            };
            // Make the request
            LoyaltyProgram response = loyaltyProgramServiceClient.CreateLoyaltyProgram(request);
            // End snippet
        }

        /// <summary>Snippet for CreateLoyaltyProgramAsync</summary>
        public async Task CreateLoyaltyProgramRequestObjectAsync()
        {
            // Snippet: CreateLoyaltyProgramAsync(CreateLoyaltyProgramRequest, CallSettings)
            // Additional: CreateLoyaltyProgramAsync(CreateLoyaltyProgramRequest, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            CreateLoyaltyProgramRequest request = new CreateLoyaltyProgramRequest
            {
                ParentAsProgramName = ProgramName.FromAccountProgram("[ACCOUNT]", "[PROGRAM]"),
                ProgramLabel = "",
                LoyaltyProgram = new LoyaltyProgram(),
            };
            // Make the request
            LoyaltyProgram response = await loyaltyProgramServiceClient.CreateLoyaltyProgramAsync(request);
            // End snippet
        }

        /// <summary>Snippet for CreateLoyaltyProgram</summary>
        public void CreateLoyaltyProgram()
        {
            // Snippet: CreateLoyaltyProgram(string, LoyaltyProgram, string, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            string parent = "accounts/[ACCOUNT]/programs/[PROGRAM]";
            LoyaltyProgram loyaltyProgram = new LoyaltyProgram();
            string programLabel = "";
            // Make the request
            LoyaltyProgram response = loyaltyProgramServiceClient.CreateLoyaltyProgram(parent, loyaltyProgram, programLabel);
            // End snippet
        }

        /// <summary>Snippet for CreateLoyaltyProgramAsync</summary>
        public async Task CreateLoyaltyProgramAsync()
        {
            // Snippet: CreateLoyaltyProgramAsync(string, LoyaltyProgram, string, CallSettings)
            // Additional: CreateLoyaltyProgramAsync(string, LoyaltyProgram, string, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "accounts/[ACCOUNT]/programs/[PROGRAM]";
            LoyaltyProgram loyaltyProgram = new LoyaltyProgram();
            string programLabel = "";
            // Make the request
            LoyaltyProgram response = await loyaltyProgramServiceClient.CreateLoyaltyProgramAsync(parent, loyaltyProgram, programLabel);
            // End snippet
        }

        /// <summary>Snippet for CreateLoyaltyProgram</summary>
        public void CreateLoyaltyProgramResourceNames()
        {
            // Snippet: CreateLoyaltyProgram(ProgramName, LoyaltyProgram, string, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            ProgramName parent = ProgramName.FromAccountProgram("[ACCOUNT]", "[PROGRAM]");
            LoyaltyProgram loyaltyProgram = new LoyaltyProgram();
            string programLabel = "";
            // Make the request
            LoyaltyProgram response = loyaltyProgramServiceClient.CreateLoyaltyProgram(parent, loyaltyProgram, programLabel);
            // End snippet
        }

        /// <summary>Snippet for CreateLoyaltyProgramAsync</summary>
        public async Task CreateLoyaltyProgramResourceNamesAsync()
        {
            // Snippet: CreateLoyaltyProgramAsync(ProgramName, LoyaltyProgram, string, CallSettings)
            // Additional: CreateLoyaltyProgramAsync(ProgramName, LoyaltyProgram, string, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            ProgramName parent = ProgramName.FromAccountProgram("[ACCOUNT]", "[PROGRAM]");
            LoyaltyProgram loyaltyProgram = new LoyaltyProgram();
            string programLabel = "";
            // Make the request
            LoyaltyProgram response = await loyaltyProgramServiceClient.CreateLoyaltyProgramAsync(parent, loyaltyProgram, programLabel);
            // End snippet
        }

        /// <summary>Snippet for GetLoyaltyProgram</summary>
        public void GetLoyaltyProgramRequestObject()
        {
            // Snippet: GetLoyaltyProgram(GetLoyaltyProgramRequest, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            GetLoyaltyProgramRequest request = new GetLoyaltyProgramRequest
            {
                LoyaltyProgramName = LoyaltyProgramName.FromAccountProgramLoyaltyProgram("[ACCOUNT]", "[PROGRAM]", "[LOYALTY_PROGRAM]"),
            };
            // Make the request
            LoyaltyProgram response = loyaltyProgramServiceClient.GetLoyaltyProgram(request);
            // End snippet
        }

        /// <summary>Snippet for GetLoyaltyProgramAsync</summary>
        public async Task GetLoyaltyProgramRequestObjectAsync()
        {
            // Snippet: GetLoyaltyProgramAsync(GetLoyaltyProgramRequest, CallSettings)
            // Additional: GetLoyaltyProgramAsync(GetLoyaltyProgramRequest, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            GetLoyaltyProgramRequest request = new GetLoyaltyProgramRequest
            {
                LoyaltyProgramName = LoyaltyProgramName.FromAccountProgramLoyaltyProgram("[ACCOUNT]", "[PROGRAM]", "[LOYALTY_PROGRAM]"),
            };
            // Make the request
            LoyaltyProgram response = await loyaltyProgramServiceClient.GetLoyaltyProgramAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetLoyaltyProgram</summary>
        public void GetLoyaltyProgram()
        {
            // Snippet: GetLoyaltyProgram(string, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            string name = "accounts/[ACCOUNT]/programs/[PROGRAM]/loyaltyPrograms/[LOYALTY_PROGRAM]";
            // Make the request
            LoyaltyProgram response = loyaltyProgramServiceClient.GetLoyaltyProgram(name);
            // End snippet
        }

        /// <summary>Snippet for GetLoyaltyProgramAsync</summary>
        public async Task GetLoyaltyProgramAsync()
        {
            // Snippet: GetLoyaltyProgramAsync(string, CallSettings)
            // Additional: GetLoyaltyProgramAsync(string, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "accounts/[ACCOUNT]/programs/[PROGRAM]/loyaltyPrograms/[LOYALTY_PROGRAM]";
            // Make the request
            LoyaltyProgram response = await loyaltyProgramServiceClient.GetLoyaltyProgramAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetLoyaltyProgram</summary>
        public void GetLoyaltyProgramResourceNames()
        {
            // Snippet: GetLoyaltyProgram(LoyaltyProgramName, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            LoyaltyProgramName name = LoyaltyProgramName.FromAccountProgramLoyaltyProgram("[ACCOUNT]", "[PROGRAM]", "[LOYALTY_PROGRAM]");
            // Make the request
            LoyaltyProgram response = loyaltyProgramServiceClient.GetLoyaltyProgram(name);
            // End snippet
        }

        /// <summary>Snippet for GetLoyaltyProgramAsync</summary>
        public async Task GetLoyaltyProgramResourceNamesAsync()
        {
            // Snippet: GetLoyaltyProgramAsync(LoyaltyProgramName, CallSettings)
            // Additional: GetLoyaltyProgramAsync(LoyaltyProgramName, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            LoyaltyProgramName name = LoyaltyProgramName.FromAccountProgramLoyaltyProgram("[ACCOUNT]", "[PROGRAM]", "[LOYALTY_PROGRAM]");
            // Make the request
            LoyaltyProgram response = await loyaltyProgramServiceClient.GetLoyaltyProgramAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListLoyaltyPrograms</summary>
        public void ListLoyaltyProgramsRequestObject()
        {
            // Snippet: ListLoyaltyPrograms(ListLoyaltyProgramsRequest, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            ListLoyaltyProgramsRequest request = new ListLoyaltyProgramsRequest
            {
                ParentAsProgramName = ProgramName.FromAccountProgram("[ACCOUNT]", "[PROGRAM]"),
            };
            // Make the request
            PagedEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> response = loyaltyProgramServiceClient.ListLoyaltyPrograms(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (LoyaltyProgram item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListLoyaltyProgramsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (LoyaltyProgram item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<LoyaltyProgram> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (LoyaltyProgram item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListLoyaltyProgramsAsync</summary>
        public async Task ListLoyaltyProgramsRequestObjectAsync()
        {
            // Snippet: ListLoyaltyProgramsAsync(ListLoyaltyProgramsRequest, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            ListLoyaltyProgramsRequest request = new ListLoyaltyProgramsRequest
            {
                ParentAsProgramName = ProgramName.FromAccountProgram("[ACCOUNT]", "[PROGRAM]"),
            };
            // Make the request
            PagedAsyncEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> response = loyaltyProgramServiceClient.ListLoyaltyProgramsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (LoyaltyProgram item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListLoyaltyProgramsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (LoyaltyProgram item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<LoyaltyProgram> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (LoyaltyProgram item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListLoyaltyPrograms</summary>
        public void ListLoyaltyPrograms()
        {
            // Snippet: ListLoyaltyPrograms(string, string, int?, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            string parent = "accounts/[ACCOUNT]/programs/[PROGRAM]";
            // Make the request
            PagedEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> response = loyaltyProgramServiceClient.ListLoyaltyPrograms(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (LoyaltyProgram item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListLoyaltyProgramsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (LoyaltyProgram item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<LoyaltyProgram> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (LoyaltyProgram item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListLoyaltyProgramsAsync</summary>
        public async Task ListLoyaltyProgramsAsync()
        {
            // Snippet: ListLoyaltyProgramsAsync(string, string, int?, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "accounts/[ACCOUNT]/programs/[PROGRAM]";
            // Make the request
            PagedAsyncEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> response = loyaltyProgramServiceClient.ListLoyaltyProgramsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (LoyaltyProgram item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListLoyaltyProgramsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (LoyaltyProgram item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<LoyaltyProgram> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (LoyaltyProgram item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListLoyaltyPrograms</summary>
        public void ListLoyaltyProgramsResourceNames()
        {
            // Snippet: ListLoyaltyPrograms(ProgramName, string, int?, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            ProgramName parent = ProgramName.FromAccountProgram("[ACCOUNT]", "[PROGRAM]");
            // Make the request
            PagedEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> response = loyaltyProgramServiceClient.ListLoyaltyPrograms(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (LoyaltyProgram item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListLoyaltyProgramsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (LoyaltyProgram item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<LoyaltyProgram> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (LoyaltyProgram item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListLoyaltyProgramsAsync</summary>
        public async Task ListLoyaltyProgramsResourceNamesAsync()
        {
            // Snippet: ListLoyaltyProgramsAsync(ProgramName, string, int?, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            ProgramName parent = ProgramName.FromAccountProgram("[ACCOUNT]", "[PROGRAM]");
            // Make the request
            PagedAsyncEnumerable<ListLoyaltyProgramsResponse, LoyaltyProgram> response = loyaltyProgramServiceClient.ListLoyaltyProgramsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (LoyaltyProgram item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListLoyaltyProgramsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (LoyaltyProgram item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<LoyaltyProgram> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (LoyaltyProgram item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for UpdateLoyaltyProgram</summary>
        public void UpdateLoyaltyProgramRequestObject()
        {
            // Snippet: UpdateLoyaltyProgram(UpdateLoyaltyProgramRequest, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            UpdateLoyaltyProgramRequest request = new UpdateLoyaltyProgramRequest
            {
                LoyaltyProgram = new LoyaltyProgram(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            LoyaltyProgram response = loyaltyProgramServiceClient.UpdateLoyaltyProgram(request);
            // End snippet
        }

        /// <summary>Snippet for UpdateLoyaltyProgramAsync</summary>
        public async Task UpdateLoyaltyProgramRequestObjectAsync()
        {
            // Snippet: UpdateLoyaltyProgramAsync(UpdateLoyaltyProgramRequest, CallSettings)
            // Additional: UpdateLoyaltyProgramAsync(UpdateLoyaltyProgramRequest, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            UpdateLoyaltyProgramRequest request = new UpdateLoyaltyProgramRequest
            {
                LoyaltyProgram = new LoyaltyProgram(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            LoyaltyProgram response = await loyaltyProgramServiceClient.UpdateLoyaltyProgramAsync(request);
            // End snippet
        }

        /// <summary>Snippet for UpdateLoyaltyProgram</summary>
        public void UpdateLoyaltyProgram()
        {
            // Snippet: UpdateLoyaltyProgram(LoyaltyProgram, FieldMask, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            LoyaltyProgram loyaltyProgram = new LoyaltyProgram();
            FieldMask updateMask = new FieldMask();
            // Make the request
            LoyaltyProgram response = loyaltyProgramServiceClient.UpdateLoyaltyProgram(loyaltyProgram, updateMask);
            // End snippet
        }

        /// <summary>Snippet for UpdateLoyaltyProgramAsync</summary>
        public async Task UpdateLoyaltyProgramAsync()
        {
            // Snippet: UpdateLoyaltyProgramAsync(LoyaltyProgram, FieldMask, CallSettings)
            // Additional: UpdateLoyaltyProgramAsync(LoyaltyProgram, FieldMask, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            LoyaltyProgram loyaltyProgram = new LoyaltyProgram();
            FieldMask updateMask = new FieldMask();
            // Make the request
            LoyaltyProgram response = await loyaltyProgramServiceClient.UpdateLoyaltyProgramAsync(loyaltyProgram, updateMask);
            // End snippet
        }

        /// <summary>Snippet for DeleteLoyaltyProgram</summary>
        public void DeleteLoyaltyProgramRequestObject()
        {
            // Snippet: DeleteLoyaltyProgram(DeleteLoyaltyProgramRequest, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            DeleteLoyaltyProgramRequest request = new DeleteLoyaltyProgramRequest
            {
                LoyaltyProgramName = LoyaltyProgramName.FromAccountProgramLoyaltyProgram("[ACCOUNT]", "[PROGRAM]", "[LOYALTY_PROGRAM]"),
            };
            // Make the request
            loyaltyProgramServiceClient.DeleteLoyaltyProgram(request);
            // End snippet
        }

        /// <summary>Snippet for DeleteLoyaltyProgramAsync</summary>
        public async Task DeleteLoyaltyProgramRequestObjectAsync()
        {
            // Snippet: DeleteLoyaltyProgramAsync(DeleteLoyaltyProgramRequest, CallSettings)
            // Additional: DeleteLoyaltyProgramAsync(DeleteLoyaltyProgramRequest, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            DeleteLoyaltyProgramRequest request = new DeleteLoyaltyProgramRequest
            {
                LoyaltyProgramName = LoyaltyProgramName.FromAccountProgramLoyaltyProgram("[ACCOUNT]", "[PROGRAM]", "[LOYALTY_PROGRAM]"),
            };
            // Make the request
            await loyaltyProgramServiceClient.DeleteLoyaltyProgramAsync(request);
            // End snippet
        }

        /// <summary>Snippet for DeleteLoyaltyProgram</summary>
        public void DeleteLoyaltyProgram()
        {
            // Snippet: DeleteLoyaltyProgram(string, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            string name = "accounts/[ACCOUNT]/programs/[PROGRAM]/loyaltyPrograms/[LOYALTY_PROGRAM]";
            // Make the request
            loyaltyProgramServiceClient.DeleteLoyaltyProgram(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteLoyaltyProgramAsync</summary>
        public async Task DeleteLoyaltyProgramAsync()
        {
            // Snippet: DeleteLoyaltyProgramAsync(string, CallSettings)
            // Additional: DeleteLoyaltyProgramAsync(string, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "accounts/[ACCOUNT]/programs/[PROGRAM]/loyaltyPrograms/[LOYALTY_PROGRAM]";
            // Make the request
            await loyaltyProgramServiceClient.DeleteLoyaltyProgramAsync(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteLoyaltyProgram</summary>
        public void DeleteLoyaltyProgramResourceNames()
        {
            // Snippet: DeleteLoyaltyProgram(LoyaltyProgramName, CallSettings)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = LoyaltyProgramServiceClient.Create();
            // Initialize request argument(s)
            LoyaltyProgramName name = LoyaltyProgramName.FromAccountProgramLoyaltyProgram("[ACCOUNT]", "[PROGRAM]", "[LOYALTY_PROGRAM]");
            // Make the request
            loyaltyProgramServiceClient.DeleteLoyaltyProgram(name);
            // End snippet
        }

        /// <summary>Snippet for DeleteLoyaltyProgramAsync</summary>
        public async Task DeleteLoyaltyProgramResourceNamesAsync()
        {
            // Snippet: DeleteLoyaltyProgramAsync(LoyaltyProgramName, CallSettings)
            // Additional: DeleteLoyaltyProgramAsync(LoyaltyProgramName, CancellationToken)
            // Create client
            LoyaltyProgramServiceClient loyaltyProgramServiceClient = await LoyaltyProgramServiceClient.CreateAsync();
            // Initialize request argument(s)
            LoyaltyProgramName name = LoyaltyProgramName.FromAccountProgramLoyaltyProgram("[ACCOUNT]", "[PROGRAM]", "[LOYALTY_PROGRAM]");
            // Make the request
            await loyaltyProgramServiceClient.DeleteLoyaltyProgramAsync(name);
            // End snippet
        }
    }
}
