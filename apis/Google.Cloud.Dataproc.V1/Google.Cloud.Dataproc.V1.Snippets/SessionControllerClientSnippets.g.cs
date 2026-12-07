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
    public sealed class AllGeneratedSessionControllerClientSnippets
    {
        /// <summary>Snippet for CreateSession</summary>
        public void CreateSessionRequestObject()
        {
            // Snippet: CreateSession(CreateSessionRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            CreateSessionRequest request = new CreateSessionRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                Session = new Session(),
                SessionId = "",
                RequestId = "",
            };
            // Make the request
            Operation<Session, SessionOperationMetadata> response = sessionControllerClient.CreateSession(request);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = sessionControllerClient.PollOnceCreateSession(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSessionAsync</summary>
        public async Task CreateSessionRequestObjectAsync()
        {
            // Snippet: CreateSessionAsync(CreateSessionRequest, CallSettings)
            // Additional: CreateSessionAsync(CreateSessionRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            CreateSessionRequest request = new CreateSessionRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                Session = new Session(),
                SessionId = "",
                RequestId = "",
            };
            // Make the request
            Operation<Session, SessionOperationMetadata> response = await sessionControllerClient.CreateSessionAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = await sessionControllerClient.PollOnceCreateSessionAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSession</summary>
        public void CreateSession()
        {
            // Snippet: CreateSession(string, Session, string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            Session session = new Session();
            string sessionId = "";
            // Make the request
            Operation<Session, SessionOperationMetadata> response = sessionControllerClient.CreateSession(parent, session, sessionId);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = sessionControllerClient.PollOnceCreateSession(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSessionAsync</summary>
        public async Task CreateSessionAsync()
        {
            // Snippet: CreateSessionAsync(string, Session, string, CallSettings)
            // Additional: CreateSessionAsync(string, Session, string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            Session session = new Session();
            string sessionId = "";
            // Make the request
            Operation<Session, SessionOperationMetadata> response = await sessionControllerClient.CreateSessionAsync(parent, session, sessionId);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = await sessionControllerClient.PollOnceCreateSessionAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSession</summary>
        public void CreateSessionResourceNames()
        {
            // Snippet: CreateSession(LocationName, Session, string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            Session session = new Session();
            string sessionId = "";
            // Make the request
            Operation<Session, SessionOperationMetadata> response = sessionControllerClient.CreateSession(parent, session, sessionId);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = sessionControllerClient.PollOnceCreateSession(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for CreateSessionAsync</summary>
        public async Task CreateSessionResourceNamesAsync()
        {
            // Snippet: CreateSessionAsync(LocationName, Session, string, CallSettings)
            // Additional: CreateSessionAsync(LocationName, Session, string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            Session session = new Session();
            string sessionId = "";
            // Make the request
            Operation<Session, SessionOperationMetadata> response = await sessionControllerClient.CreateSessionAsync(parent, session, sessionId);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = await sessionControllerClient.PollOnceCreateSessionAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for GetSession</summary>
        public void GetSessionRequestObject()
        {
            // Snippet: GetSession(GetSessionRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            GetSessionRequest request = new GetSessionRequest
            {
                SessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            Session response = sessionControllerClient.GetSession(request);
            // End snippet
        }

        /// <summary>Snippet for GetSessionAsync</summary>
        public async Task GetSessionRequestObjectAsync()
        {
            // Snippet: GetSessionAsync(GetSessionRequest, CallSettings)
            // Additional: GetSessionAsync(GetSessionRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            GetSessionRequest request = new GetSessionRequest
            {
                SessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            Session response = await sessionControllerClient.GetSessionAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetSession</summary>
        public void GetSession()
        {
            // Snippet: GetSession(string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            Session response = sessionControllerClient.GetSession(name);
            // End snippet
        }

        /// <summary>Snippet for GetSessionAsync</summary>
        public async Task GetSessionAsync()
        {
            // Snippet: GetSessionAsync(string, CallSettings)
            // Additional: GetSessionAsync(string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            Session response = await sessionControllerClient.GetSessionAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetSession</summary>
        public void GetSessionResourceNames()
        {
            // Snippet: GetSession(SessionName, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SessionName name = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            Session response = sessionControllerClient.GetSession(name);
            // End snippet
        }

        /// <summary>Snippet for GetSessionAsync</summary>
        public async Task GetSessionResourceNamesAsync()
        {
            // Snippet: GetSessionAsync(SessionName, CallSettings)
            // Additional: GetSessionAsync(SessionName, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SessionName name = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            Session response = await sessionControllerClient.GetSessionAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListSessions</summary>
        public void ListSessionsRequestObject()
        {
            // Snippet: ListSessions(ListSessionsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            ListSessionsRequest request = new ListSessionsRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                Filter = "",
            };
            // Make the request
            PagedEnumerable<ListSessionsResponse, Session> response = sessionControllerClient.ListSessions(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Session item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListSessionsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Session item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Session> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Session item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSessionsAsync</summary>
        public async Task ListSessionsRequestObjectAsync()
        {
            // Snippet: ListSessionsAsync(ListSessionsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            ListSessionsRequest request = new ListSessionsRequest
            {
                ParentAsLocationName = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]"),
                Filter = "",
            };
            // Make the request
            PagedAsyncEnumerable<ListSessionsResponse, Session> response = sessionControllerClient.ListSessionsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Session item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListSessionsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Session item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Session> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Session item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSessions</summary>
        public void ListSessions()
        {
            // Snippet: ListSessions(string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedEnumerable<ListSessionsResponse, Session> response = sessionControllerClient.ListSessions(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Session item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListSessionsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Session item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Session> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Session item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSessionsAsync</summary>
        public async Task ListSessionsAsync()
        {
            // Snippet: ListSessionsAsync(string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]";
            // Make the request
            PagedAsyncEnumerable<ListSessionsResponse, Session> response = sessionControllerClient.ListSessionsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Session item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListSessionsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Session item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Session> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Session item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSessions</summary>
        public void ListSessionsResourceNames()
        {
            // Snippet: ListSessions(LocationName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedEnumerable<ListSessionsResponse, Session> response = sessionControllerClient.ListSessions(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (Session item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListSessionsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Session item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Session> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Session item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListSessionsAsync</summary>
        public async Task ListSessionsResourceNamesAsync()
        {
            // Snippet: ListSessionsAsync(LocationName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            LocationName parent = LocationName.FromProjectLocation("[PROJECT]", "[LOCATION]");
            // Make the request
            PagedAsyncEnumerable<ListSessionsResponse, Session> response = sessionControllerClient.ListSessionsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (Session item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListSessionsResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (Session item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<Session> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (Session item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for TerminateSession</summary>
        public void TerminateSessionRequestObject()
        {
            // Snippet: TerminateSession(TerminateSessionRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            TerminateSessionRequest request = new TerminateSessionRequest
            {
                SessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                RequestId = "",
            };
            // Make the request
            Operation<Session, SessionOperationMetadata> response = sessionControllerClient.TerminateSession(request);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = sessionControllerClient.PollOnceTerminateSession(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for TerminateSessionAsync</summary>
        public async Task TerminateSessionRequestObjectAsync()
        {
            // Snippet: TerminateSessionAsync(TerminateSessionRequest, CallSettings)
            // Additional: TerminateSessionAsync(TerminateSessionRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            TerminateSessionRequest request = new TerminateSessionRequest
            {
                SessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                RequestId = "",
            };
            // Make the request
            Operation<Session, SessionOperationMetadata> response = await sessionControllerClient.TerminateSessionAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = await sessionControllerClient.PollOnceTerminateSessionAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for TerminateSession</summary>
        public void TerminateSession()
        {
            // Snippet: TerminateSession(string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            Operation<Session, SessionOperationMetadata> response = sessionControllerClient.TerminateSession(name);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = sessionControllerClient.PollOnceTerminateSession(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for TerminateSessionAsync</summary>
        public async Task TerminateSessionAsync()
        {
            // Snippet: TerminateSessionAsync(string, CallSettings)
            // Additional: TerminateSessionAsync(string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            Operation<Session, SessionOperationMetadata> response = await sessionControllerClient.TerminateSessionAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = await sessionControllerClient.PollOnceTerminateSessionAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for TerminateSession</summary>
        public void TerminateSessionResourceNames()
        {
            // Snippet: TerminateSession(SessionName, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SessionName name = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            Operation<Session, SessionOperationMetadata> response = sessionControllerClient.TerminateSession(name);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = sessionControllerClient.PollOnceTerminateSession(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for TerminateSessionAsync</summary>
        public async Task TerminateSessionResourceNamesAsync()
        {
            // Snippet: TerminateSessionAsync(SessionName, CallSettings)
            // Additional: TerminateSessionAsync(SessionName, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SessionName name = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            Operation<Session, SessionOperationMetadata> response = await sessionControllerClient.TerminateSessionAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = await sessionControllerClient.PollOnceTerminateSessionAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSession</summary>
        public void DeleteSessionRequestObject()
        {
            // Snippet: DeleteSession(DeleteSessionRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            DeleteSessionRequest request = new DeleteSessionRequest
            {
                SessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                RequestId = "",
            };
            // Make the request
            Operation<Session, SessionOperationMetadata> response = sessionControllerClient.DeleteSession(request);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = sessionControllerClient.PollOnceDeleteSession(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSessionAsync</summary>
        public async Task DeleteSessionRequestObjectAsync()
        {
            // Snippet: DeleteSessionAsync(DeleteSessionRequest, CallSettings)
            // Additional: DeleteSessionAsync(DeleteSessionRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            DeleteSessionRequest request = new DeleteSessionRequest
            {
                SessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                RequestId = "",
            };
            // Make the request
            Operation<Session, SessionOperationMetadata> response = await sessionControllerClient.DeleteSessionAsync(request);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = await sessionControllerClient.PollOnceDeleteSessionAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSession</summary>
        public void DeleteSession()
        {
            // Snippet: DeleteSession(string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            Operation<Session, SessionOperationMetadata> response = sessionControllerClient.DeleteSession(name);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = sessionControllerClient.PollOnceDeleteSession(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSessionAsync</summary>
        public async Task DeleteSessionAsync()
        {
            // Snippet: DeleteSessionAsync(string, CallSettings)
            // Additional: DeleteSessionAsync(string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            Operation<Session, SessionOperationMetadata> response = await sessionControllerClient.DeleteSessionAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = await sessionControllerClient.PollOnceDeleteSessionAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSession</summary>
        public void DeleteSessionResourceNames()
        {
            // Snippet: DeleteSession(SessionName, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SessionName name = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            Operation<Session, SessionOperationMetadata> response = sessionControllerClient.DeleteSession(name);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = response.PollUntilCompleted();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = sessionControllerClient.PollOnceDeleteSession(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for DeleteSessionAsync</summary>
        public async Task DeleteSessionResourceNamesAsync()
        {
            // Snippet: DeleteSessionAsync(SessionName, CallSettings)
            // Additional: DeleteSessionAsync(SessionName, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SessionName name = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            Operation<Session, SessionOperationMetadata> response = await sessionControllerClient.DeleteSessionAsync(name);

            // Poll until the returned long-running operation is complete
            Operation<Session, SessionOperationMetadata> completedResponse = await response.PollUntilCompletedAsync();
            // Retrieve the operation result
            Session result = completedResponse.Result;

            // Or get the name of the operation
            string operationName = response.Name;
            // This name can be stored, then the long-running operation retrieved later by name
            Operation<Session, SessionOperationMetadata> retrievedResponse = await sessionControllerClient.PollOnceDeleteSessionAsync(operationName);
            // Check if the retrieved long-running operation has completed
            if (retrievedResponse.IsCompleted)
            {
                // If it has completed, then access the result
                Session retrievedResult = retrievedResponse.Result;
            }
            // End snippet
        }

        /// <summary>Snippet for SearchSessionSparkApplications</summary>
        public void SearchSessionSparkApplicationsRequestObject()
        {
            // Snippet: SearchSessionSparkApplications(SearchSessionSparkApplicationsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SearchSessionSparkApplicationsRequest request = new SearchSessionSparkApplicationsRequest
            {
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> response = sessionControllerClient.SearchSessionSparkApplications(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationsAsync</summary>
        public async Task SearchSessionSparkApplicationsRequestObjectAsync()
        {
            // Snippet: SearchSessionSparkApplicationsAsync(SearchSessionSparkApplicationsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSessionSparkApplicationsRequest request = new SearchSessionSparkApplicationsRequest
            {
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> response = sessionControllerClient.SearchSessionSparkApplicationsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplications</summary>
        public void SearchSessionSparkApplications()
        {
            // Snippet: SearchSessionSparkApplications(string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> response = sessionControllerClient.SearchSessionSparkApplications(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationsAsync</summary>
        public async Task SearchSessionSparkApplicationsAsync()
        {
            // Snippet: SearchSessionSparkApplicationsAsync(string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> response = sessionControllerClient.SearchSessionSparkApplicationsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplications</summary>
        public void SearchSessionSparkApplicationsResourceNames()
        {
            // Snippet: SearchSessionSparkApplications(SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> response = sessionControllerClient.SearchSessionSparkApplications(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationsAsync</summary>
        public async Task SearchSessionSparkApplicationsResourceNamesAsync()
        {
            // Snippet: SearchSessionSparkApplicationsAsync(SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationsResponse, SparkApplication> response = sessionControllerClient.SearchSessionSparkApplicationsAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SparkApplication item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for AccessSessionSparkApplication</summary>
        public void AccessSessionSparkApplicationRequestObject()
        {
            // Snippet: AccessSessionSparkApplication(AccessSessionSparkApplicationRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            AccessSessionSparkApplicationRequest request = new AccessSessionSparkApplicationRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            AccessSessionSparkApplicationResponse response = sessionControllerClient.AccessSessionSparkApplication(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationAsync</summary>
        public async Task AccessSessionSparkApplicationRequestObjectAsync()
        {
            // Snippet: AccessSessionSparkApplicationAsync(AccessSessionSparkApplicationRequest, CallSettings)
            // Additional: AccessSessionSparkApplicationAsync(AccessSessionSparkApplicationRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSessionSparkApplicationRequest request = new AccessSessionSparkApplicationRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            AccessSessionSparkApplicationResponse response = await sessionControllerClient.AccessSessionSparkApplicationAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplication</summary>
        public void AccessSessionSparkApplication()
        {
            // Snippet: AccessSessionSparkApplication(string, string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            AccessSessionSparkApplicationResponse response = sessionControllerClient.AccessSessionSparkApplication(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationAsync</summary>
        public async Task AccessSessionSparkApplicationAsync()
        {
            // Snippet: AccessSessionSparkApplicationAsync(string, string, CallSettings)
            // Additional: AccessSessionSparkApplicationAsync(string, string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            AccessSessionSparkApplicationResponse response = await sessionControllerClient.AccessSessionSparkApplicationAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplication</summary>
        public void AccessSessionSparkApplicationResourceNames()
        {
            // Snippet: AccessSessionSparkApplication(SparkApplicationName, SessionName, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            AccessSessionSparkApplicationResponse response = sessionControllerClient.AccessSessionSparkApplication(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationAsync</summary>
        public async Task AccessSessionSparkApplicationResourceNamesAsync()
        {
            // Snippet: AccessSessionSparkApplicationAsync(SparkApplicationName, SessionName, CallSettings)
            // Additional: AccessSessionSparkApplicationAsync(SparkApplicationName, SessionName, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            AccessSessionSparkApplicationResponse response = await sessionControllerClient.AccessSessionSparkApplicationAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SearchSessionSparkApplicationJobs</summary>
        public void SearchSessionSparkApplicationJobsRequestObject()
        {
            // Snippet: SearchSessionSparkApplicationJobs(SearchSessionSparkApplicationJobsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SearchSessionSparkApplicationJobsRequest request = new SearchSessionSparkApplicationJobsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                JobStatus = JobExecutionStatus.Unspecified,
                JobIds = { 0L, },
            };
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> response = sessionControllerClient.SearchSessionSparkApplicationJobs(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationJobsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationJobsAsync</summary>
        public async Task SearchSessionSparkApplicationJobsRequestObjectAsync()
        {
            // Snippet: SearchSessionSparkApplicationJobsAsync(SearchSessionSparkApplicationJobsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSessionSparkApplicationJobsRequest request = new SearchSessionSparkApplicationJobsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                JobStatus = JobExecutionStatus.Unspecified,
                JobIds = { 0L, },
            };
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> response = sessionControllerClient.SearchSessionSparkApplicationJobsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationJobsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationJobs</summary>
        public void SearchSessionSparkApplicationJobs()
        {
            // Snippet: SearchSessionSparkApplicationJobs(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> response = sessionControllerClient.SearchSessionSparkApplicationJobs(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationJobsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationJobsAsync</summary>
        public async Task SearchSessionSparkApplicationJobsAsync()
        {
            // Snippet: SearchSessionSparkApplicationJobsAsync(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> response = sessionControllerClient.SearchSessionSparkApplicationJobsAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationJobsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationJobs</summary>
        public void SearchSessionSparkApplicationJobsResourceNames()
        {
            // Snippet: SearchSessionSparkApplicationJobs(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> response = sessionControllerClient.SearchSessionSparkApplicationJobs(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationJobsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationJobsAsync</summary>
        public async Task SearchSessionSparkApplicationJobsResourceNamesAsync()
        {
            // Snippet: SearchSessionSparkApplicationJobsAsync(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationJobsResponse, JobData> response = sessionControllerClient.SearchSessionSparkApplicationJobsAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (JobData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationJobsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for AccessSessionSparkApplicationJob</summary>
        public void AccessSessionSparkApplicationJobRequestObject()
        {
            // Snippet: AccessSessionSparkApplicationJob(AccessSessionSparkApplicationJobRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            AccessSessionSparkApplicationJobRequest request = new AccessSessionSparkApplicationJobRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                JobId = 0L,
            };
            // Make the request
            AccessSessionSparkApplicationJobResponse response = sessionControllerClient.AccessSessionSparkApplicationJob(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationJobAsync</summary>
        public async Task AccessSessionSparkApplicationJobRequestObjectAsync()
        {
            // Snippet: AccessSessionSparkApplicationJobAsync(AccessSessionSparkApplicationJobRequest, CallSettings)
            // Additional: AccessSessionSparkApplicationJobAsync(AccessSessionSparkApplicationJobRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSessionSparkApplicationJobRequest request = new AccessSessionSparkApplicationJobRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                JobId = 0L,
            };
            // Make the request
            AccessSessionSparkApplicationJobResponse response = await sessionControllerClient.AccessSessionSparkApplicationJobAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationJob</summary>
        public void AccessSessionSparkApplicationJob()
        {
            // Snippet: AccessSessionSparkApplicationJob(string, string, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long jobId = 0L;
            // Make the request
            AccessSessionSparkApplicationJobResponse response = sessionControllerClient.AccessSessionSparkApplicationJob(name, parent, jobId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationJobAsync</summary>
        public async Task AccessSessionSparkApplicationJobAsync()
        {
            // Snippet: AccessSessionSparkApplicationJobAsync(string, string, long, CallSettings)
            // Additional: AccessSessionSparkApplicationJobAsync(string, string, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long jobId = 0L;
            // Make the request
            AccessSessionSparkApplicationJobResponse response = await sessionControllerClient.AccessSessionSparkApplicationJobAsync(name, parent, jobId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationJob</summary>
        public void AccessSessionSparkApplicationJobResourceNames()
        {
            // Snippet: AccessSessionSparkApplicationJob(SparkApplicationName, SessionName, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long jobId = 0L;
            // Make the request
            AccessSessionSparkApplicationJobResponse response = sessionControllerClient.AccessSessionSparkApplicationJob(name, parent, jobId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationJobAsync</summary>
        public async Task AccessSessionSparkApplicationJobResourceNamesAsync()
        {
            // Snippet: AccessSessionSparkApplicationJobAsync(SparkApplicationName, SessionName, long, CallSettings)
            // Additional: AccessSessionSparkApplicationJobAsync(SparkApplicationName, SessionName, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long jobId = 0L;
            // Make the request
            AccessSessionSparkApplicationJobResponse response = await sessionControllerClient.AccessSessionSparkApplicationJobAsync(name, parent, jobId);
            // End snippet
        }

        /// <summary>Snippet for SearchSessionSparkApplicationStages</summary>
        public void SearchSessionSparkApplicationStagesRequestObject()
        {
            // Snippet: SearchSessionSparkApplicationStages(SearchSessionSparkApplicationStagesRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SearchSessionSparkApplicationStagesRequest request = new SearchSessionSparkApplicationStagesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageStatus = StageStatus.Unspecified,
                SummaryMetricsMask = new FieldMask(),
                StageIds = { 0L, },
            };
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStages(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationStagesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStagesAsync</summary>
        public async Task SearchSessionSparkApplicationStagesRequestObjectAsync()
        {
            // Snippet: SearchSessionSparkApplicationStagesAsync(SearchSessionSparkApplicationStagesRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSessionSparkApplicationStagesRequest request = new SearchSessionSparkApplicationStagesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageStatus = StageStatus.Unspecified,
                SummaryMetricsMask = new FieldMask(),
                StageIds = { 0L, },
            };
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStagesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationStagesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStages</summary>
        public void SearchSessionSparkApplicationStages()
        {
            // Snippet: SearchSessionSparkApplicationStages(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStages(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationStagesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStagesAsync</summary>
        public async Task SearchSessionSparkApplicationStagesAsync()
        {
            // Snippet: SearchSessionSparkApplicationStagesAsync(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStagesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationStagesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStages</summary>
        public void SearchSessionSparkApplicationStagesResourceNames()
        {
            // Snippet: SearchSessionSparkApplicationStages(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStages(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationStagesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStagesAsync</summary>
        public async Task SearchSessionSparkApplicationStagesResourceNamesAsync()
        {
            // Snippet: SearchSessionSparkApplicationStagesAsync(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationStagesResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStagesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationStagesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttempts</summary>
        public void SearchSessionSparkApplicationStageAttemptsRequestObject()
        {
            // Snippet: SearchSessionSparkApplicationStageAttempts(SearchSessionSparkApplicationStageAttemptsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SearchSessionSparkApplicationStageAttemptsRequest request = new SearchSessionSparkApplicationStageAttemptsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttempts(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttemptsAsync</summary>
        public async Task SearchSessionSparkApplicationStageAttemptsRequestObjectAsync()
        {
            // Snippet: SearchSessionSparkApplicationStageAttemptsAsync(SearchSessionSparkApplicationStageAttemptsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSessionSparkApplicationStageAttemptsRequest request = new SearchSessionSparkApplicationStageAttemptsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttemptsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttempts</summary>
        public void SearchSessionSparkApplicationStageAttempts()
        {
            // Snippet: SearchSessionSparkApplicationStageAttempts(string, string, long, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttempts(name, parent, stageId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttemptsAsync</summary>
        public async Task SearchSessionSparkApplicationStageAttemptsAsync()
        {
            // Snippet: SearchSessionSparkApplicationStageAttemptsAsync(string, string, long, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttemptsAsync(name, parent, stageId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttempts</summary>
        public void SearchSessionSparkApplicationStageAttemptsResourceNames()
        {
            // Snippet: SearchSessionSparkApplicationStageAttempts(SparkApplicationName, SessionName, long, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttempts(name, parent, stageId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttemptsAsync</summary>
        public async Task SearchSessionSparkApplicationStageAttemptsResourceNamesAsync()
        {
            // Snippet: SearchSessionSparkApplicationStageAttemptsAsync(SparkApplicationName, SessionName, long, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptsResponse, StageData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttemptsAsync(name, parent, stageId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (StageData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationStageAttemptsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for AccessSessionSparkApplicationStageAttempt</summary>
        public void AccessSessionSparkApplicationStageAttemptRequestObject()
        {
            // Snippet: AccessSessionSparkApplicationStageAttempt(AccessSessionSparkApplicationStageAttemptRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            AccessSessionSparkApplicationStageAttemptRequest request = new AccessSessionSparkApplicationStageAttemptRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                StageAttemptId = 0,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            AccessSessionSparkApplicationStageAttemptResponse response = sessionControllerClient.AccessSessionSparkApplicationStageAttempt(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageAttemptAsync</summary>
        public async Task AccessSessionSparkApplicationStageAttemptRequestObjectAsync()
        {
            // Snippet: AccessSessionSparkApplicationStageAttemptAsync(AccessSessionSparkApplicationStageAttemptRequest, CallSettings)
            // Additional: AccessSessionSparkApplicationStageAttemptAsync(AccessSessionSparkApplicationStageAttemptRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSessionSparkApplicationStageAttemptRequest request = new AccessSessionSparkApplicationStageAttemptRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                StageAttemptId = 0,
                SummaryMetricsMask = new FieldMask(),
            };
            // Make the request
            AccessSessionSparkApplicationStageAttemptResponse response = await sessionControllerClient.AccessSessionSparkApplicationStageAttemptAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageAttempt</summary>
        public void AccessSessionSparkApplicationStageAttempt()
        {
            // Snippet: AccessSessionSparkApplicationStageAttempt(string, string, long, int, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            AccessSessionSparkApplicationStageAttemptResponse response = sessionControllerClient.AccessSessionSparkApplicationStageAttempt(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageAttemptAsync</summary>
        public async Task AccessSessionSparkApplicationStageAttemptAsync()
        {
            // Snippet: AccessSessionSparkApplicationStageAttemptAsync(string, string, long, int, CallSettings)
            // Additional: AccessSessionSparkApplicationStageAttemptAsync(string, string, long, int, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            AccessSessionSparkApplicationStageAttemptResponse response = await sessionControllerClient.AccessSessionSparkApplicationStageAttemptAsync(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageAttempt</summary>
        public void AccessSessionSparkApplicationStageAttemptResourceNames()
        {
            // Snippet: AccessSessionSparkApplicationStageAttempt(SparkApplicationName, SessionName, long, int, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            AccessSessionSparkApplicationStageAttemptResponse response = sessionControllerClient.AccessSessionSparkApplicationStageAttempt(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageAttemptAsync</summary>
        public async Task AccessSessionSparkApplicationStageAttemptResourceNamesAsync()
        {
            // Snippet: AccessSessionSparkApplicationStageAttemptAsync(SparkApplicationName, SessionName, long, int, CallSettings)
            // Additional: AccessSessionSparkApplicationStageAttemptAsync(SparkApplicationName, SessionName, long, int, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            AccessSessionSparkApplicationStageAttemptResponse response = await sessionControllerClient.AccessSessionSparkApplicationStageAttemptAsync(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttemptTasks</summary>
        public void SearchSessionSparkApplicationStageAttemptTasksRequestObject()
        {
            // Snippet: SearchSessionSparkApplicationStageAttemptTasks(SearchSessionSparkApplicationStageAttemptTasksRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SearchSessionSparkApplicationStageAttemptTasksRequest request = new SearchSessionSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttemptTasks(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SearchSessionSparkApplicationStageAttemptTasksRequestObjectAsync()
        {
            // Snippet: SearchSessionSparkApplicationStageAttemptTasksAsync(SearchSessionSparkApplicationStageAttemptTasksRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSessionSparkApplicationStageAttemptTasksRequest request = new SearchSessionSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttemptTasksAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttemptTasks</summary>
        public void SearchSessionSparkApplicationStageAttemptTasks()
        {
            // Snippet: SearchSessionSparkApplicationStageAttemptTasks(string, string, long, int, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttemptTasks(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SearchSessionSparkApplicationStageAttemptTasksAsync()
        {
            // Snippet: SearchSessionSparkApplicationStageAttemptTasksAsync(string, string, long, int, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttemptTasks</summary>
        public void SearchSessionSparkApplicationStageAttemptTasksResourceNames()
        {
            // Snippet: SearchSessionSparkApplicationStageAttemptTasks(SparkApplicationName, SessionName, long, int, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttemptTasks(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SearchSessionSparkApplicationStageAttemptTasksResourceNamesAsync()
        {
            // Snippet: SearchSessionSparkApplicationStageAttemptTasksAsync(SparkApplicationName, SessionName, long, int, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationStageAttemptTasksResponse, TaskData> response = sessionControllerClient.SearchSessionSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (TaskData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationStageAttemptTasksResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutors</summary>
        public void SearchSessionSparkApplicationExecutorsRequestObject()
        {
            // Snippet: SearchSessionSparkApplicationExecutors(SearchSessionSparkApplicationExecutorsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SearchSessionSparkApplicationExecutorsRequest request = new SearchSessionSparkApplicationExecutorsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                ExecutorStatus = ExecutorStatus.Unspecified,
            };
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutors(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationExecutorsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutorsAsync</summary>
        public async Task SearchSessionSparkApplicationExecutorsRequestObjectAsync()
        {
            // Snippet: SearchSessionSparkApplicationExecutorsAsync(SearchSessionSparkApplicationExecutorsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSessionSparkApplicationExecutorsRequest request = new SearchSessionSparkApplicationExecutorsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                ExecutorStatus = ExecutorStatus.Unspecified,
            };
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutorsAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationExecutorsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutors</summary>
        public void SearchSessionSparkApplicationExecutors()
        {
            // Snippet: SearchSessionSparkApplicationExecutors(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutors(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationExecutorsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutorsAsync</summary>
        public async Task SearchSessionSparkApplicationExecutorsAsync()
        {
            // Snippet: SearchSessionSparkApplicationExecutorsAsync(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutorsAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationExecutorsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutors</summary>
        public void SearchSessionSparkApplicationExecutorsResourceNames()
        {
            // Snippet: SearchSessionSparkApplicationExecutors(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutors(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationExecutorsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutorsAsync</summary>
        public async Task SearchSessionSparkApplicationExecutorsResourceNamesAsync()
        {
            // Snippet: SearchSessionSparkApplicationExecutorsAsync(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorsResponse, ExecutorSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutorsAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationExecutorsResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutorStageSummary</summary>
        public void SearchSessionSparkApplicationExecutorStageSummaryRequestObject()
        {
            // Snippet: SearchSessionSparkApplicationExecutorStageSummary(SearchSessionSparkApplicationExecutorStageSummaryRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SearchSessionSparkApplicationExecutorStageSummaryRequest request = new SearchSessionSparkApplicationExecutorStageSummaryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutorStageSummary(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutorStageSummaryAsync</summary>
        public async Task SearchSessionSparkApplicationExecutorStageSummaryRequestObjectAsync()
        {
            // Snippet: SearchSessionSparkApplicationExecutorStageSummaryAsync(SearchSessionSparkApplicationExecutorStageSummaryRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSessionSparkApplicationExecutorStageSummaryRequest request = new SearchSessionSparkApplicationExecutorStageSummaryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutorStageSummaryAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutorStageSummary</summary>
        public void SearchSessionSparkApplicationExecutorStageSummary()
        {
            // Snippet: SearchSessionSparkApplicationExecutorStageSummary(string, string, long, int, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutorStageSummary(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutorStageSummaryAsync</summary>
        public async Task SearchSessionSparkApplicationExecutorStageSummaryAsync()
        {
            // Snippet: SearchSessionSparkApplicationExecutorStageSummaryAsync(string, string, long, int, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutorStageSummaryAsync(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutorStageSummary</summary>
        public void SearchSessionSparkApplicationExecutorStageSummaryResourceNames()
        {
            // Snippet: SearchSessionSparkApplicationExecutorStageSummary(SparkApplicationName, SessionName, long, int, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutorStageSummary(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationExecutorStageSummaryAsync</summary>
        public async Task SearchSessionSparkApplicationExecutorStageSummaryResourceNamesAsync()
        {
            // Snippet: SearchSessionSparkApplicationExecutorStageSummaryAsync(SparkApplicationName, SessionName, long, int, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationExecutorStageSummaryResponse, ExecutorStageSummary> response = sessionControllerClient.SearchSessionSparkApplicationExecutorStageSummaryAsync(name, parent, stageId, stageAttemptId);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (ExecutorStageSummary item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationExecutorStageSummaryResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationSqlQueries</summary>
        public void SearchSessionSparkApplicationSqlQueriesRequestObject()
        {
            // Snippet: SearchSessionSparkApplicationSqlQueries(SearchSessionSparkApplicationSqlQueriesRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SearchSessionSparkApplicationSqlQueriesRequest request = new SearchSessionSparkApplicationSqlQueriesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                Details = false,
                PlanDescription = false,
                OperationIds = { "", },
            };
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationSqlQueries(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationSqlQueriesAsync</summary>
        public async Task SearchSessionSparkApplicationSqlQueriesRequestObjectAsync()
        {
            // Snippet: SearchSessionSparkApplicationSqlQueriesAsync(SearchSessionSparkApplicationSqlQueriesRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSessionSparkApplicationSqlQueriesRequest request = new SearchSessionSparkApplicationSqlQueriesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                Details = false,
                PlanDescription = false,
                OperationIds = { "", },
            };
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationSqlQueriesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationSqlQueries</summary>
        public void SearchSessionSparkApplicationSqlQueries()
        {
            // Snippet: SearchSessionSparkApplicationSqlQueries(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationSqlQueries(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationSqlQueriesAsync</summary>
        public async Task SearchSessionSparkApplicationSqlQueriesAsync()
        {
            // Snippet: SearchSessionSparkApplicationSqlQueriesAsync(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationSqlQueriesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationSqlQueries</summary>
        public void SearchSessionSparkApplicationSqlQueriesResourceNames()
        {
            // Snippet: SearchSessionSparkApplicationSqlQueries(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationSqlQueries(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationSqlQueriesAsync</summary>
        public async Task SearchSessionSparkApplicationSqlQueriesResourceNamesAsync()
        {
            // Snippet: SearchSessionSparkApplicationSqlQueriesAsync(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationSqlQueriesResponse, SqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationSqlQueriesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (SqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for AccessSessionSparkApplicationSqlQuery</summary>
        public void AccessSessionSparkApplicationSqlQueryRequestObject()
        {
            // Snippet: AccessSessionSparkApplicationSqlQuery(AccessSessionSparkApplicationSqlQueryRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            AccessSessionSparkApplicationSqlQueryRequest request = new AccessSessionSparkApplicationSqlQueryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                ExecutionId = 0L,
                Details = false,
                PlanDescription = false,
            };
            // Make the request
            AccessSessionSparkApplicationSqlQueryResponse response = sessionControllerClient.AccessSessionSparkApplicationSqlQuery(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlQueryAsync</summary>
        public async Task AccessSessionSparkApplicationSqlQueryRequestObjectAsync()
        {
            // Snippet: AccessSessionSparkApplicationSqlQueryAsync(AccessSessionSparkApplicationSqlQueryRequest, CallSettings)
            // Additional: AccessSessionSparkApplicationSqlQueryAsync(AccessSessionSparkApplicationSqlQueryRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSessionSparkApplicationSqlQueryRequest request = new AccessSessionSparkApplicationSqlQueryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                ExecutionId = 0L,
                Details = false,
                PlanDescription = false,
            };
            // Make the request
            AccessSessionSparkApplicationSqlQueryResponse response = await sessionControllerClient.AccessSessionSparkApplicationSqlQueryAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlQuery</summary>
        public void AccessSessionSparkApplicationSqlQuery()
        {
            // Snippet: AccessSessionSparkApplicationSqlQuery(string, string, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationSqlQueryResponse response = sessionControllerClient.AccessSessionSparkApplicationSqlQuery(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlQueryAsync</summary>
        public async Task AccessSessionSparkApplicationSqlQueryAsync()
        {
            // Snippet: AccessSessionSparkApplicationSqlQueryAsync(string, string, long, CallSettings)
            // Additional: AccessSessionSparkApplicationSqlQueryAsync(string, string, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationSqlQueryResponse response = await sessionControllerClient.AccessSessionSparkApplicationSqlQueryAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlQuery</summary>
        public void AccessSessionSparkApplicationSqlQueryResourceNames()
        {
            // Snippet: AccessSessionSparkApplicationSqlQuery(SparkApplicationName, SessionName, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationSqlQueryResponse response = sessionControllerClient.AccessSessionSparkApplicationSqlQuery(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlQueryAsync</summary>
        public async Task AccessSessionSparkApplicationSqlQueryResourceNamesAsync()
        {
            // Snippet: AccessSessionSparkApplicationSqlQueryAsync(SparkApplicationName, SessionName, long, CallSettings)
            // Additional: AccessSessionSparkApplicationSqlQueryAsync(SparkApplicationName, SessionName, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationSqlQueryResponse response = await sessionControllerClient.AccessSessionSparkApplicationSqlQueryAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlSparkPlanGraph</summary>
        public void AccessSessionSparkApplicationSqlSparkPlanGraphRequestObject()
        {
            // Snippet: AccessSessionSparkApplicationSqlSparkPlanGraph(AccessSessionSparkApplicationSqlSparkPlanGraphRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            AccessSessionSparkApplicationSqlSparkPlanGraphRequest request = new AccessSessionSparkApplicationSqlSparkPlanGraphRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                ExecutionId = 0L,
            };
            // Make the request
            AccessSessionSparkApplicationSqlSparkPlanGraphResponse response = sessionControllerClient.AccessSessionSparkApplicationSqlSparkPlanGraph(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlSparkPlanGraphAsync</summary>
        public async Task AccessSessionSparkApplicationSqlSparkPlanGraphRequestObjectAsync()
        {
            // Snippet: AccessSessionSparkApplicationSqlSparkPlanGraphAsync(AccessSessionSparkApplicationSqlSparkPlanGraphRequest, CallSettings)
            // Additional: AccessSessionSparkApplicationSqlSparkPlanGraphAsync(AccessSessionSparkApplicationSqlSparkPlanGraphRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSessionSparkApplicationSqlSparkPlanGraphRequest request = new AccessSessionSparkApplicationSqlSparkPlanGraphRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                ExecutionId = 0L,
            };
            // Make the request
            AccessSessionSparkApplicationSqlSparkPlanGraphResponse response = await sessionControllerClient.AccessSessionSparkApplicationSqlSparkPlanGraphAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlSparkPlanGraph</summary>
        public void AccessSessionSparkApplicationSqlSparkPlanGraph()
        {
            // Snippet: AccessSessionSparkApplicationSqlSparkPlanGraph(string, string, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationSqlSparkPlanGraphResponse response = sessionControllerClient.AccessSessionSparkApplicationSqlSparkPlanGraph(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlSparkPlanGraphAsync</summary>
        public async Task AccessSessionSparkApplicationSqlSparkPlanGraphAsync()
        {
            // Snippet: AccessSessionSparkApplicationSqlSparkPlanGraphAsync(string, string, long, CallSettings)
            // Additional: AccessSessionSparkApplicationSqlSparkPlanGraphAsync(string, string, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationSqlSparkPlanGraphResponse response = await sessionControllerClient.AccessSessionSparkApplicationSqlSparkPlanGraphAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlSparkPlanGraph</summary>
        public void AccessSessionSparkApplicationSqlSparkPlanGraphResourceNames()
        {
            // Snippet: AccessSessionSparkApplicationSqlSparkPlanGraph(SparkApplicationName, SessionName, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationSqlSparkPlanGraphResponse response = sessionControllerClient.AccessSessionSparkApplicationSqlSparkPlanGraph(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationSqlSparkPlanGraphAsync</summary>
        public async Task AccessSessionSparkApplicationSqlSparkPlanGraphResourceNamesAsync()
        {
            // Snippet: AccessSessionSparkApplicationSqlSparkPlanGraphAsync(SparkApplicationName, SessionName, long, CallSettings)
            // Additional: AccessSessionSparkApplicationSqlSparkPlanGraphAsync(SparkApplicationName, SessionName, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationSqlSparkPlanGraphResponse response = await sessionControllerClient.AccessSessionSparkApplicationSqlSparkPlanGraphAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageRddOperationGraph</summary>
        public void AccessSessionSparkApplicationStageRddOperationGraphRequestObject()
        {
            // Snippet: AccessSessionSparkApplicationStageRddOperationGraph(AccessSessionSparkApplicationStageRddOperationGraphRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            AccessSessionSparkApplicationStageRddOperationGraphRequest request = new AccessSessionSparkApplicationStageRddOperationGraphRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
            };
            // Make the request
            AccessSessionSparkApplicationStageRddOperationGraphResponse response = sessionControllerClient.AccessSessionSparkApplicationStageRddOperationGraph(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageRddOperationGraphAsync</summary>
        public async Task AccessSessionSparkApplicationStageRddOperationGraphRequestObjectAsync()
        {
            // Snippet: AccessSessionSparkApplicationStageRddOperationGraphAsync(AccessSessionSparkApplicationStageRddOperationGraphRequest, CallSettings)
            // Additional: AccessSessionSparkApplicationStageRddOperationGraphAsync(AccessSessionSparkApplicationStageRddOperationGraphRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSessionSparkApplicationStageRddOperationGraphRequest request = new AccessSessionSparkApplicationStageRddOperationGraphRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
            };
            // Make the request
            AccessSessionSparkApplicationStageRddOperationGraphResponse response = await sessionControllerClient.AccessSessionSparkApplicationStageRddOperationGraphAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageRddOperationGraph</summary>
        public void AccessSessionSparkApplicationStageRddOperationGraph()
        {
            // Snippet: AccessSessionSparkApplicationStageRddOperationGraph(string, string, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            // Make the request
            AccessSessionSparkApplicationStageRddOperationGraphResponse response = sessionControllerClient.AccessSessionSparkApplicationStageRddOperationGraph(name, parent, stageId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageRddOperationGraphAsync</summary>
        public async Task AccessSessionSparkApplicationStageRddOperationGraphAsync()
        {
            // Snippet: AccessSessionSparkApplicationStageRddOperationGraphAsync(string, string, long, CallSettings)
            // Additional: AccessSessionSparkApplicationStageRddOperationGraphAsync(string, string, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            // Make the request
            AccessSessionSparkApplicationStageRddOperationGraphResponse response = await sessionControllerClient.AccessSessionSparkApplicationStageRddOperationGraphAsync(name, parent, stageId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageRddOperationGraph</summary>
        public void AccessSessionSparkApplicationStageRddOperationGraphResourceNames()
        {
            // Snippet: AccessSessionSparkApplicationStageRddOperationGraph(SparkApplicationName, SessionName, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            // Make the request
            AccessSessionSparkApplicationStageRddOperationGraphResponse response = sessionControllerClient.AccessSessionSparkApplicationStageRddOperationGraph(name, parent, stageId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationStageRddOperationGraphAsync</summary>
        public async Task AccessSessionSparkApplicationStageRddOperationGraphResourceNamesAsync()
        {
            // Snippet: AccessSessionSparkApplicationStageRddOperationGraphAsync(SparkApplicationName, SessionName, long, CallSettings)
            // Additional: AccessSessionSparkApplicationStageRddOperationGraphAsync(SparkApplicationName, SessionName, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            // Make the request
            AccessSessionSparkApplicationStageRddOperationGraphResponse response = await sessionControllerClient.AccessSessionSparkApplicationStageRddOperationGraphAsync(name, parent, stageId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationEnvironmentInfo</summary>
        public void AccessSessionSparkApplicationEnvironmentInfoRequestObject()
        {
            // Snippet: AccessSessionSparkApplicationEnvironmentInfo(AccessSessionSparkApplicationEnvironmentInfoRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            AccessSessionSparkApplicationEnvironmentInfoRequest request = new AccessSessionSparkApplicationEnvironmentInfoRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            AccessSessionSparkApplicationEnvironmentInfoResponse response = sessionControllerClient.AccessSessionSparkApplicationEnvironmentInfo(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationEnvironmentInfoAsync</summary>
        public async Task AccessSessionSparkApplicationEnvironmentInfoRequestObjectAsync()
        {
            // Snippet: AccessSessionSparkApplicationEnvironmentInfoAsync(AccessSessionSparkApplicationEnvironmentInfoRequest, CallSettings)
            // Additional: AccessSessionSparkApplicationEnvironmentInfoAsync(AccessSessionSparkApplicationEnvironmentInfoRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSessionSparkApplicationEnvironmentInfoRequest request = new AccessSessionSparkApplicationEnvironmentInfoRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            AccessSessionSparkApplicationEnvironmentInfoResponse response = await sessionControllerClient.AccessSessionSparkApplicationEnvironmentInfoAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationEnvironmentInfo</summary>
        public void AccessSessionSparkApplicationEnvironmentInfo()
        {
            // Snippet: AccessSessionSparkApplicationEnvironmentInfo(string, string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            AccessSessionSparkApplicationEnvironmentInfoResponse response = sessionControllerClient.AccessSessionSparkApplicationEnvironmentInfo(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationEnvironmentInfoAsync</summary>
        public async Task AccessSessionSparkApplicationEnvironmentInfoAsync()
        {
            // Snippet: AccessSessionSparkApplicationEnvironmentInfoAsync(string, string, CallSettings)
            // Additional: AccessSessionSparkApplicationEnvironmentInfoAsync(string, string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            AccessSessionSparkApplicationEnvironmentInfoResponse response = await sessionControllerClient.AccessSessionSparkApplicationEnvironmentInfoAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationEnvironmentInfo</summary>
        public void AccessSessionSparkApplicationEnvironmentInfoResourceNames()
        {
            // Snippet: AccessSessionSparkApplicationEnvironmentInfo(SparkApplicationName, SessionName, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            AccessSessionSparkApplicationEnvironmentInfoResponse response = sessionControllerClient.AccessSessionSparkApplicationEnvironmentInfo(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationEnvironmentInfoAsync</summary>
        public async Task AccessSessionSparkApplicationEnvironmentInfoResourceNamesAsync()
        {
            // Snippet: AccessSessionSparkApplicationEnvironmentInfoAsync(SparkApplicationName, SessionName, CallSettings)
            // Additional: AccessSessionSparkApplicationEnvironmentInfoAsync(SparkApplicationName, SessionName, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            AccessSessionSparkApplicationEnvironmentInfoResponse response = await sessionControllerClient.AccessSessionSparkApplicationEnvironmentInfoAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationJobs</summary>
        public void SummarizeSessionSparkApplicationJobsRequestObject()
        {
            // Snippet: SummarizeSessionSparkApplicationJobs(SummarizeSessionSparkApplicationJobsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SummarizeSessionSparkApplicationJobsRequest request = new SummarizeSessionSparkApplicationJobsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                JobIds = { 0L, },
            };
            // Make the request
            SummarizeSessionSparkApplicationJobsResponse response = sessionControllerClient.SummarizeSessionSparkApplicationJobs(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationJobsAsync</summary>
        public async Task SummarizeSessionSparkApplicationJobsRequestObjectAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationJobsAsync(SummarizeSessionSparkApplicationJobsRequest, CallSettings)
            // Additional: SummarizeSessionSparkApplicationJobsAsync(SummarizeSessionSparkApplicationJobsRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SummarizeSessionSparkApplicationJobsRequest request = new SummarizeSessionSparkApplicationJobsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                JobIds = { 0L, },
            };
            // Make the request
            SummarizeSessionSparkApplicationJobsResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationJobsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationJobs</summary>
        public void SummarizeSessionSparkApplicationJobs()
        {
            // Snippet: SummarizeSessionSparkApplicationJobs(string, string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            SummarizeSessionSparkApplicationJobsResponse response = sessionControllerClient.SummarizeSessionSparkApplicationJobs(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationJobsAsync</summary>
        public async Task SummarizeSessionSparkApplicationJobsAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationJobsAsync(string, string, CallSettings)
            // Additional: SummarizeSessionSparkApplicationJobsAsync(string, string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            SummarizeSessionSparkApplicationJobsResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationJobsAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationJobs</summary>
        public void SummarizeSessionSparkApplicationJobsResourceNames()
        {
            // Snippet: SummarizeSessionSparkApplicationJobs(SparkApplicationName, SessionName, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            SummarizeSessionSparkApplicationJobsResponse response = sessionControllerClient.SummarizeSessionSparkApplicationJobs(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationJobsAsync</summary>
        public async Task SummarizeSessionSparkApplicationJobsResourceNamesAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationJobsAsync(SparkApplicationName, SessionName, CallSettings)
            // Additional: SummarizeSessionSparkApplicationJobsAsync(SparkApplicationName, SessionName, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            SummarizeSessionSparkApplicationJobsResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationJobsAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStages</summary>
        public void SummarizeSessionSparkApplicationStagesRequestObject()
        {
            // Snippet: SummarizeSessionSparkApplicationStages(SummarizeSessionSparkApplicationStagesRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SummarizeSessionSparkApplicationStagesRequest request = new SummarizeSessionSparkApplicationStagesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageIds = { 0L, },
            };
            // Make the request
            SummarizeSessionSparkApplicationStagesResponse response = sessionControllerClient.SummarizeSessionSparkApplicationStages(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStagesAsync</summary>
        public async Task SummarizeSessionSparkApplicationStagesRequestObjectAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationStagesAsync(SummarizeSessionSparkApplicationStagesRequest, CallSettings)
            // Additional: SummarizeSessionSparkApplicationStagesAsync(SummarizeSessionSparkApplicationStagesRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SummarizeSessionSparkApplicationStagesRequest request = new SummarizeSessionSparkApplicationStagesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageIds = { 0L, },
            };
            // Make the request
            SummarizeSessionSparkApplicationStagesResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationStagesAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStages</summary>
        public void SummarizeSessionSparkApplicationStages()
        {
            // Snippet: SummarizeSessionSparkApplicationStages(string, string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            SummarizeSessionSparkApplicationStagesResponse response = sessionControllerClient.SummarizeSessionSparkApplicationStages(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStagesAsync</summary>
        public async Task SummarizeSessionSparkApplicationStagesAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationStagesAsync(string, string, CallSettings)
            // Additional: SummarizeSessionSparkApplicationStagesAsync(string, string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            SummarizeSessionSparkApplicationStagesResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationStagesAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStages</summary>
        public void SummarizeSessionSparkApplicationStagesResourceNames()
        {
            // Snippet: SummarizeSessionSparkApplicationStages(SparkApplicationName, SessionName, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            SummarizeSessionSparkApplicationStagesResponse response = sessionControllerClient.SummarizeSessionSparkApplicationStages(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStagesAsync</summary>
        public async Task SummarizeSessionSparkApplicationStagesResourceNamesAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationStagesAsync(SparkApplicationName, SessionName, CallSettings)
            // Additional: SummarizeSessionSparkApplicationStagesAsync(SparkApplicationName, SessionName, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            SummarizeSessionSparkApplicationStagesResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationStagesAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStageAttemptTasks</summary>
        public void SummarizeSessionSparkApplicationStageAttemptTasksRequestObject()
        {
            // Snippet: SummarizeSessionSparkApplicationStageAttemptTasks(SummarizeSessionSparkApplicationStageAttemptTasksRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SummarizeSessionSparkApplicationStageAttemptTasksRequest request = new SummarizeSessionSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            SummarizeSessionSparkApplicationStageAttemptTasksResponse response = sessionControllerClient.SummarizeSessionSparkApplicationStageAttemptTasks(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SummarizeSessionSparkApplicationStageAttemptTasksRequestObjectAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationStageAttemptTasksAsync(SummarizeSessionSparkApplicationStageAttemptTasksRequest, CallSettings)
            // Additional: SummarizeSessionSparkApplicationStageAttemptTasksAsync(SummarizeSessionSparkApplicationStageAttemptTasksRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SummarizeSessionSparkApplicationStageAttemptTasksRequest request = new SummarizeSessionSparkApplicationStageAttemptTasksRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                StageId = 0L,
                StageAttemptId = 0,
            };
            // Make the request
            SummarizeSessionSparkApplicationStageAttemptTasksResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationStageAttemptTasksAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStageAttemptTasks</summary>
        public void SummarizeSessionSparkApplicationStageAttemptTasks()
        {
            // Snippet: SummarizeSessionSparkApplicationStageAttemptTasks(string, string, long, int, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            SummarizeSessionSparkApplicationStageAttemptTasksResponse response = sessionControllerClient.SummarizeSessionSparkApplicationStageAttemptTasks(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SummarizeSessionSparkApplicationStageAttemptTasksAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationStageAttemptTasksAsync(string, string, long, int, CallSettings)
            // Additional: SummarizeSessionSparkApplicationStageAttemptTasksAsync(string, string, long, int, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            SummarizeSessionSparkApplicationStageAttemptTasksResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStageAttemptTasks</summary>
        public void SummarizeSessionSparkApplicationStageAttemptTasksResourceNames()
        {
            // Snippet: SummarizeSessionSparkApplicationStageAttemptTasks(SparkApplicationName, SessionName, long, int, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            SummarizeSessionSparkApplicationStageAttemptTasksResponse response = sessionControllerClient.SummarizeSessionSparkApplicationStageAttemptTasks(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationStageAttemptTasksAsync</summary>
        public async Task SummarizeSessionSparkApplicationStageAttemptTasksResourceNamesAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationStageAttemptTasksAsync(SparkApplicationName, SessionName, long, int, CallSettings)
            // Additional: SummarizeSessionSparkApplicationStageAttemptTasksAsync(SparkApplicationName, SessionName, long, int, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long stageId = 0L;
            int stageAttemptId = 0;
            // Make the request
            SummarizeSessionSparkApplicationStageAttemptTasksResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationStageAttemptTasksAsync(name, parent, stageId, stageAttemptId);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationExecutors</summary>
        public void SummarizeSessionSparkApplicationExecutorsRequestObject()
        {
            // Snippet: SummarizeSessionSparkApplicationExecutors(SummarizeSessionSparkApplicationExecutorsRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SummarizeSessionSparkApplicationExecutorsRequest request = new SummarizeSessionSparkApplicationExecutorsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            SummarizeSessionSparkApplicationExecutorsResponse response = sessionControllerClient.SummarizeSessionSparkApplicationExecutors(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationExecutorsAsync</summary>
        public async Task SummarizeSessionSparkApplicationExecutorsRequestObjectAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationExecutorsAsync(SummarizeSessionSparkApplicationExecutorsRequest, CallSettings)
            // Additional: SummarizeSessionSparkApplicationExecutorsAsync(SummarizeSessionSparkApplicationExecutorsRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SummarizeSessionSparkApplicationExecutorsRequest request = new SummarizeSessionSparkApplicationExecutorsRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            SummarizeSessionSparkApplicationExecutorsResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationExecutorsAsync(request);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationExecutors</summary>
        public void SummarizeSessionSparkApplicationExecutors()
        {
            // Snippet: SummarizeSessionSparkApplicationExecutors(string, string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            SummarizeSessionSparkApplicationExecutorsResponse response = sessionControllerClient.SummarizeSessionSparkApplicationExecutors(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationExecutorsAsync</summary>
        public async Task SummarizeSessionSparkApplicationExecutorsAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationExecutorsAsync(string, string, CallSettings)
            // Additional: SummarizeSessionSparkApplicationExecutorsAsync(string, string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            SummarizeSessionSparkApplicationExecutorsResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationExecutorsAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationExecutors</summary>
        public void SummarizeSessionSparkApplicationExecutorsResourceNames()
        {
            // Snippet: SummarizeSessionSparkApplicationExecutors(SparkApplicationName, SessionName, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            SummarizeSessionSparkApplicationExecutorsResponse response = sessionControllerClient.SummarizeSessionSparkApplicationExecutors(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SummarizeSessionSparkApplicationExecutorsAsync</summary>
        public async Task SummarizeSessionSparkApplicationExecutorsResourceNamesAsync()
        {
            // Snippet: SummarizeSessionSparkApplicationExecutorsAsync(SparkApplicationName, SessionName, CallSettings)
            // Additional: SummarizeSessionSparkApplicationExecutorsAsync(SparkApplicationName, SessionName, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            SummarizeSessionSparkApplicationExecutorsResponse response = await sessionControllerClient.SummarizeSessionSparkApplicationExecutorsAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for SearchSessionSparkApplicationNativeSqlQueries</summary>
        public void SearchSessionSparkApplicationNativeSqlQueriesRequestObject()
        {
            // Snippet: SearchSessionSparkApplicationNativeSqlQueries(SearchSessionSparkApplicationNativeSqlQueriesRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SearchSessionSparkApplicationNativeSqlQueriesRequest request = new SearchSessionSparkApplicationNativeSqlQueriesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationNativeSqlQueries(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationNativeSqlQueriesAsync</summary>
        public async Task SearchSessionSparkApplicationNativeSqlQueriesRequestObjectAsync()
        {
            // Snippet: SearchSessionSparkApplicationNativeSqlQueriesAsync(SearchSessionSparkApplicationNativeSqlQueriesRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SearchSessionSparkApplicationNativeSqlQueriesRequest request = new SearchSessionSparkApplicationNativeSqlQueriesRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationNativeSqlQueriesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationNativeSqlQueries</summary>
        public void SearchSessionSparkApplicationNativeSqlQueries()
        {
            // Snippet: SearchSessionSparkApplicationNativeSqlQueries(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationNativeSqlQueries(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationNativeSqlQueriesAsync</summary>
        public async Task SearchSessionSparkApplicationNativeSqlQueriesAsync()
        {
            // Snippet: SearchSessionSparkApplicationNativeSqlQueriesAsync(string, string, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationNativeSqlQueriesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationNativeSqlQueries</summary>
        public void SearchSessionSparkApplicationNativeSqlQueriesResourceNames()
        {
            // Snippet: SearchSessionSparkApplicationNativeSqlQueries(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationNativeSqlQueries(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (SearchSessionSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for SearchSessionSparkApplicationNativeSqlQueriesAsync</summary>
        public async Task SearchSessionSparkApplicationNativeSqlQueriesResourceNamesAsync()
        {
            // Snippet: SearchSessionSparkApplicationNativeSqlQueriesAsync(SparkApplicationName, SessionName, string, int?, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            PagedAsyncEnumerable<SearchSessionSparkApplicationNativeSqlQueriesResponse, NativeSqlExecutionUiData> response = sessionControllerClient.SearchSessionSparkApplicationNativeSqlQueriesAsync(name, parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (NativeSqlExecutionUiData item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (SearchSessionSparkApplicationNativeSqlQueriesResponse page in response.AsRawResponses())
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

        /// <summary>Snippet for AccessSessionSparkApplicationNativeSqlQuery</summary>
        public void AccessSessionSparkApplicationNativeSqlQueryRequestObject()
        {
            // Snippet: AccessSessionSparkApplicationNativeSqlQuery(AccessSessionSparkApplicationNativeSqlQueryRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            AccessSessionSparkApplicationNativeSqlQueryRequest request = new AccessSessionSparkApplicationNativeSqlQueryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                ExecutionId = 0L,
            };
            // Make the request
            AccessSessionSparkApplicationNativeSqlQueryResponse response = sessionControllerClient.AccessSessionSparkApplicationNativeSqlQuery(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeSqlQueryAsync</summary>
        public async Task AccessSessionSparkApplicationNativeSqlQueryRequestObjectAsync()
        {
            // Snippet: AccessSessionSparkApplicationNativeSqlQueryAsync(AccessSessionSparkApplicationNativeSqlQueryRequest, CallSettings)
            // Additional: AccessSessionSparkApplicationNativeSqlQueryAsync(AccessSessionSparkApplicationNativeSqlQueryRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSessionSparkApplicationNativeSqlQueryRequest request = new AccessSessionSparkApplicationNativeSqlQueryRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
                ExecutionId = 0L,
            };
            // Make the request
            AccessSessionSparkApplicationNativeSqlQueryResponse response = await sessionControllerClient.AccessSessionSparkApplicationNativeSqlQueryAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeSqlQuery</summary>
        public void AccessSessionSparkApplicationNativeSqlQuery()
        {
            // Snippet: AccessSessionSparkApplicationNativeSqlQuery(string, string, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationNativeSqlQueryResponse response = sessionControllerClient.AccessSessionSparkApplicationNativeSqlQuery(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeSqlQueryAsync</summary>
        public async Task AccessSessionSparkApplicationNativeSqlQueryAsync()
        {
            // Snippet: AccessSessionSparkApplicationNativeSqlQueryAsync(string, string, long, CallSettings)
            // Additional: AccessSessionSparkApplicationNativeSqlQueryAsync(string, string, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationNativeSqlQueryResponse response = await sessionControllerClient.AccessSessionSparkApplicationNativeSqlQueryAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeSqlQuery</summary>
        public void AccessSessionSparkApplicationNativeSqlQueryResourceNames()
        {
            // Snippet: AccessSessionSparkApplicationNativeSqlQuery(SparkApplicationName, SessionName, long, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationNativeSqlQueryResponse response = sessionControllerClient.AccessSessionSparkApplicationNativeSqlQuery(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeSqlQueryAsync</summary>
        public async Task AccessSessionSparkApplicationNativeSqlQueryResourceNamesAsync()
        {
            // Snippet: AccessSessionSparkApplicationNativeSqlQueryAsync(SparkApplicationName, SessionName, long, CallSettings)
            // Additional: AccessSessionSparkApplicationNativeSqlQueryAsync(SparkApplicationName, SessionName, long, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            long executionId = 0L;
            // Make the request
            AccessSessionSparkApplicationNativeSqlQueryResponse response = await sessionControllerClient.AccessSessionSparkApplicationNativeSqlQueryAsync(name, parent, executionId);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeBuildInfo</summary>
        public void AccessSessionSparkApplicationNativeBuildInfoRequestObject()
        {
            // Snippet: AccessSessionSparkApplicationNativeBuildInfo(AccessSessionSparkApplicationNativeBuildInfoRequest, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            AccessSessionSparkApplicationNativeBuildInfoRequest request = new AccessSessionSparkApplicationNativeBuildInfoRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            AccessSessionSparkApplicationNativeBuildInfoResponse response = sessionControllerClient.AccessSessionSparkApplicationNativeBuildInfo(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeBuildInfoAsync</summary>
        public async Task AccessSessionSparkApplicationNativeBuildInfoRequestObjectAsync()
        {
            // Snippet: AccessSessionSparkApplicationNativeBuildInfoAsync(AccessSessionSparkApplicationNativeBuildInfoRequest, CallSettings)
            // Additional: AccessSessionSparkApplicationNativeBuildInfoAsync(AccessSessionSparkApplicationNativeBuildInfoRequest, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            AccessSessionSparkApplicationNativeBuildInfoRequest request = new AccessSessionSparkApplicationNativeBuildInfoRequest
            {
                SparkApplicationName = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]"),
                ParentAsSessionName = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]"),
            };
            // Make the request
            AccessSessionSparkApplicationNativeBuildInfoResponse response = await sessionControllerClient.AccessSessionSparkApplicationNativeBuildInfoAsync(request);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeBuildInfo</summary>
        public void AccessSessionSparkApplicationNativeBuildInfo()
        {
            // Snippet: AccessSessionSparkApplicationNativeBuildInfo(string, string, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            AccessSessionSparkApplicationNativeBuildInfoResponse response = sessionControllerClient.AccessSessionSparkApplicationNativeBuildInfo(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeBuildInfoAsync</summary>
        public async Task AccessSessionSparkApplicationNativeBuildInfoAsync()
        {
            // Snippet: AccessSessionSparkApplicationNativeBuildInfoAsync(string, string, CallSettings)
            // Additional: AccessSessionSparkApplicationNativeBuildInfoAsync(string, string, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            string name = "projects/[PROJECT]/locations/[LOCATION]/batches/[BATCH]/sparkApplications/[APPLICATION]";
            string parent = "projects/[PROJECT]/locations/[LOCATION]/sessions/[SESSION]";
            // Make the request
            AccessSessionSparkApplicationNativeBuildInfoResponse response = await sessionControllerClient.AccessSessionSparkApplicationNativeBuildInfoAsync(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeBuildInfo</summary>
        public void AccessSessionSparkApplicationNativeBuildInfoResourceNames()
        {
            // Snippet: AccessSessionSparkApplicationNativeBuildInfo(SparkApplicationName, SessionName, CallSettings)
            // Create client
            SessionControllerClient sessionControllerClient = SessionControllerClient.Create();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            AccessSessionSparkApplicationNativeBuildInfoResponse response = sessionControllerClient.AccessSessionSparkApplicationNativeBuildInfo(name, parent);
            // End snippet
        }

        /// <summary>Snippet for AccessSessionSparkApplicationNativeBuildInfoAsync</summary>
        public async Task AccessSessionSparkApplicationNativeBuildInfoResourceNamesAsync()
        {
            // Snippet: AccessSessionSparkApplicationNativeBuildInfoAsync(SparkApplicationName, SessionName, CallSettings)
            // Additional: AccessSessionSparkApplicationNativeBuildInfoAsync(SparkApplicationName, SessionName, CancellationToken)
            // Create client
            SessionControllerClient sessionControllerClient = await SessionControllerClient.CreateAsync();
            // Initialize request argument(s)
            SparkApplicationName name = SparkApplicationName.FromProjectLocationBatchApplication("[PROJECT]", "[LOCATION]", "[BATCH]", "[APPLICATION]");
            SessionName parent = SessionName.FromProjectLocationSession("[PROJECT]", "[LOCATION]", "[SESSION]");
            // Make the request
            AccessSessionSparkApplicationNativeBuildInfoResponse response = await sessionControllerClient.AccessSessionSparkApplicationNativeBuildInfoAsync(name, parent);
            // End snippet
        }
    }
}
