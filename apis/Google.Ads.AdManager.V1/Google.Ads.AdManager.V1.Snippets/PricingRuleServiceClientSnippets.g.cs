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
    using Google.Protobuf.WellKnownTypes;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>Generated snippets.</summary>
    public sealed class AllGeneratedPricingRuleServiceClientSnippets
    {
        /// <summary>Snippet for GetPricingRule</summary>
        public void GetPricingRuleRequestObject()
        {
            // Snippet: GetPricingRule(GetPricingRuleRequest, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            GetPricingRuleRequest request = new GetPricingRuleRequest
            {
                PricingRuleName = PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
            };
            // Make the request
            PricingRule response = pricingRuleServiceClient.GetPricingRule(request);
            // End snippet
        }

        /// <summary>Snippet for GetPricingRuleAsync</summary>
        public async Task GetPricingRuleRequestObjectAsync()
        {
            // Snippet: GetPricingRuleAsync(GetPricingRuleRequest, CallSettings)
            // Additional: GetPricingRuleAsync(GetPricingRuleRequest, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            GetPricingRuleRequest request = new GetPricingRuleRequest
            {
                PricingRuleName = PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
            };
            // Make the request
            PricingRule response = await pricingRuleServiceClient.GetPricingRuleAsync(request);
            // End snippet
        }

        /// <summary>Snippet for GetPricingRule</summary>
        public void GetPricingRule()
        {
            // Snippet: GetPricingRule(string, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/pricingRules/[PRICING_RULE]";
            // Make the request
            PricingRule response = pricingRuleServiceClient.GetPricingRule(name);
            // End snippet
        }

        /// <summary>Snippet for GetPricingRuleAsync</summary>
        public async Task GetPricingRuleAsync()
        {
            // Snippet: GetPricingRuleAsync(string, CallSettings)
            // Additional: GetPricingRuleAsync(string, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            string name = "networks/[NETWORK_CODE]/pricingRules/[PRICING_RULE]";
            // Make the request
            PricingRule response = await pricingRuleServiceClient.GetPricingRuleAsync(name);
            // End snippet
        }

        /// <summary>Snippet for GetPricingRule</summary>
        public void GetPricingRuleResourceNames()
        {
            // Snippet: GetPricingRule(PricingRuleName, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            PricingRuleName name = PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]");
            // Make the request
            PricingRule response = pricingRuleServiceClient.GetPricingRule(name);
            // End snippet
        }

        /// <summary>Snippet for GetPricingRuleAsync</summary>
        public async Task GetPricingRuleResourceNamesAsync()
        {
            // Snippet: GetPricingRuleAsync(PricingRuleName, CallSettings)
            // Additional: GetPricingRuleAsync(PricingRuleName, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            PricingRuleName name = PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]");
            // Make the request
            PricingRule response = await pricingRuleServiceClient.GetPricingRuleAsync(name);
            // End snippet
        }

        /// <summary>Snippet for ListPricingRules</summary>
        public void ListPricingRulesRequestObject()
        {
            // Snippet: ListPricingRules(ListPricingRulesRequest, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            ListPricingRulesRequest request = new ListPricingRulesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedEnumerable<ListPricingRulesResponse, PricingRule> response = pricingRuleServiceClient.ListPricingRules(request);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (PricingRule item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListPricingRulesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (PricingRule item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<PricingRule> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (PricingRule item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListPricingRulesAsync</summary>
        public async Task ListPricingRulesRequestObjectAsync()
        {
            // Snippet: ListPricingRulesAsync(ListPricingRulesRequest, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            ListPricingRulesRequest request = new ListPricingRulesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                Filter = "",
                OrderBy = "",
                Skip = 0,
            };
            // Make the request
            PagedAsyncEnumerable<ListPricingRulesResponse, PricingRule> response = pricingRuleServiceClient.ListPricingRulesAsync(request);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (PricingRule item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListPricingRulesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (PricingRule item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<PricingRule> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (PricingRule item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListPricingRules</summary>
        public void ListPricingRules()
        {
            // Snippet: ListPricingRules(string, string, int?, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedEnumerable<ListPricingRulesResponse, PricingRule> response = pricingRuleServiceClient.ListPricingRules(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (PricingRule item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListPricingRulesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (PricingRule item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<PricingRule> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (PricingRule item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListPricingRulesAsync</summary>
        public async Task ListPricingRulesAsync()
        {
            // Snippet: ListPricingRulesAsync(string, string, int?, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            // Make the request
            PagedAsyncEnumerable<ListPricingRulesResponse, PricingRule> response = pricingRuleServiceClient.ListPricingRulesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (PricingRule item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListPricingRulesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (PricingRule item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<PricingRule> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (PricingRule item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListPricingRules</summary>
        public void ListPricingRulesResourceNames()
        {
            // Snippet: ListPricingRules(NetworkName, string, int?, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedEnumerable<ListPricingRulesResponse, PricingRule> response = pricingRuleServiceClient.ListPricingRules(parent);

            // Iterate over all response items, lazily performing RPCs as required
            foreach (PricingRule item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            foreach (ListPricingRulesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (PricingRule item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<PricingRule> singlePage = response.ReadPage(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (PricingRule item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for ListPricingRulesAsync</summary>
        public async Task ListPricingRulesResourceNamesAsync()
        {
            // Snippet: ListPricingRulesAsync(NetworkName, string, int?, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            // Make the request
            PagedAsyncEnumerable<ListPricingRulesResponse, PricingRule> response = pricingRuleServiceClient.ListPricingRulesAsync(parent);

            // Iterate over all response items, lazily performing RPCs as required
            await foreach (PricingRule item in response)
            {
                // Do something with each item
                Console.WriteLine(item);
            }

            // Or iterate over pages (of server-defined size), performing one RPC per page
            await foreach (ListPricingRulesResponse page in response.AsRawResponses())
            {
                // Do something with each page of items
                Console.WriteLine("A page of results:");
                foreach (PricingRule item in page)
                {
                    // Do something with each item
                    Console.WriteLine(item);
                }
            }

            // Or retrieve a single page of known size (unless it's the final page), performing as many RPCs as required
            int pageSize = 10;
            Page<PricingRule> singlePage = await response.ReadPageAsync(pageSize);
            // Do something with the page of items
            Console.WriteLine($"A page of {pageSize} results (unless it's the final page):");
            foreach (PricingRule item in singlePage)
            {
                // Do something with each item
                Console.WriteLine(item);
            }
            // Store the pageToken, for when the next page is required.
            string nextPageToken = singlePage.NextPageToken;
            // End snippet
        }

        /// <summary>Snippet for CreatePricingRule</summary>
        public void CreatePricingRuleRequestObject()
        {
            // Snippet: CreatePricingRule(CreatePricingRuleRequest, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            CreatePricingRuleRequest request = new CreatePricingRuleRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                PricingRule = new PricingRule(),
            };
            // Make the request
            PricingRule response = pricingRuleServiceClient.CreatePricingRule(request);
            // End snippet
        }

        /// <summary>Snippet for CreatePricingRuleAsync</summary>
        public async Task CreatePricingRuleRequestObjectAsync()
        {
            // Snippet: CreatePricingRuleAsync(CreatePricingRuleRequest, CallSettings)
            // Additional: CreatePricingRuleAsync(CreatePricingRuleRequest, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            CreatePricingRuleRequest request = new CreatePricingRuleRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                PricingRule = new PricingRule(),
            };
            // Make the request
            PricingRule response = await pricingRuleServiceClient.CreatePricingRuleAsync(request);
            // End snippet
        }

        /// <summary>Snippet for CreatePricingRule</summary>
        public void CreatePricingRule()
        {
            // Snippet: CreatePricingRule(string, PricingRule, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            PricingRule pricingRule = new PricingRule();
            // Make the request
            PricingRule response = pricingRuleServiceClient.CreatePricingRule(parent, pricingRule);
            // End snippet
        }

        /// <summary>Snippet for CreatePricingRuleAsync</summary>
        public async Task CreatePricingRuleAsync()
        {
            // Snippet: CreatePricingRuleAsync(string, PricingRule, CallSettings)
            // Additional: CreatePricingRuleAsync(string, PricingRule, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            PricingRule pricingRule = new PricingRule();
            // Make the request
            PricingRule response = await pricingRuleServiceClient.CreatePricingRuleAsync(parent, pricingRule);
            // End snippet
        }

        /// <summary>Snippet for CreatePricingRule</summary>
        public void CreatePricingRuleResourceNames()
        {
            // Snippet: CreatePricingRule(NetworkName, PricingRule, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            PricingRule pricingRule = new PricingRule();
            // Make the request
            PricingRule response = pricingRuleServiceClient.CreatePricingRule(parent, pricingRule);
            // End snippet
        }

        /// <summary>Snippet for CreatePricingRuleAsync</summary>
        public async Task CreatePricingRuleResourceNamesAsync()
        {
            // Snippet: CreatePricingRuleAsync(NetworkName, PricingRule, CallSettings)
            // Additional: CreatePricingRuleAsync(NetworkName, PricingRule, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            PricingRule pricingRule = new PricingRule();
            // Make the request
            PricingRule response = await pricingRuleServiceClient.CreatePricingRuleAsync(parent, pricingRule);
            // End snippet
        }

        /// <summary>Snippet for UpdatePricingRule</summary>
        public void UpdatePricingRuleRequestObject()
        {
            // Snippet: UpdatePricingRule(UpdatePricingRuleRequest, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            UpdatePricingRuleRequest request = new UpdatePricingRuleRequest
            {
                PricingRule = new PricingRule(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            PricingRule response = pricingRuleServiceClient.UpdatePricingRule(request);
            // End snippet
        }

        /// <summary>Snippet for UpdatePricingRuleAsync</summary>
        public async Task UpdatePricingRuleRequestObjectAsync()
        {
            // Snippet: UpdatePricingRuleAsync(UpdatePricingRuleRequest, CallSettings)
            // Additional: UpdatePricingRuleAsync(UpdatePricingRuleRequest, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            UpdatePricingRuleRequest request = new UpdatePricingRuleRequest
            {
                PricingRule = new PricingRule(),
                UpdateMask = new FieldMask(),
            };
            // Make the request
            PricingRule response = await pricingRuleServiceClient.UpdatePricingRuleAsync(request);
            // End snippet
        }

        /// <summary>Snippet for UpdatePricingRule</summary>
        public void UpdatePricingRule()
        {
            // Snippet: UpdatePricingRule(PricingRule, FieldMask, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            PricingRule pricingRule = new PricingRule();
            FieldMask updateMask = new FieldMask();
            // Make the request
            PricingRule response = pricingRuleServiceClient.UpdatePricingRule(pricingRule, updateMask);
            // End snippet
        }

        /// <summary>Snippet for UpdatePricingRuleAsync</summary>
        public async Task UpdatePricingRuleAsync()
        {
            // Snippet: UpdatePricingRuleAsync(PricingRule, FieldMask, CallSettings)
            // Additional: UpdatePricingRuleAsync(PricingRule, FieldMask, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            PricingRule pricingRule = new PricingRule();
            FieldMask updateMask = new FieldMask();
            // Make the request
            PricingRule response = await pricingRuleServiceClient.UpdatePricingRuleAsync(pricingRule, updateMask);
            // End snippet
        }

        /// <summary>Snippet for BatchActivatePricingRules</summary>
        public void BatchActivatePricingRulesRequestObject()
        {
            // Snippet: BatchActivatePricingRules(BatchActivatePricingRulesRequest, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            BatchActivatePricingRulesRequest request = new BatchActivatePricingRulesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                PricingRuleNames =
                {
                    PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
                },
            };
            // Make the request
            BatchActivatePricingRulesResponse response = pricingRuleServiceClient.BatchActivatePricingRules(request);
            // End snippet
        }

        /// <summary>Snippet for BatchActivatePricingRulesAsync</summary>
        public async Task BatchActivatePricingRulesRequestObjectAsync()
        {
            // Snippet: BatchActivatePricingRulesAsync(BatchActivatePricingRulesRequest, CallSettings)
            // Additional: BatchActivatePricingRulesAsync(BatchActivatePricingRulesRequest, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchActivatePricingRulesRequest request = new BatchActivatePricingRulesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                PricingRuleNames =
                {
                    PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
                },
            };
            // Make the request
            BatchActivatePricingRulesResponse response = await pricingRuleServiceClient.BatchActivatePricingRulesAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchActivatePricingRules</summary>
        public void BatchActivatePricingRules()
        {
            // Snippet: BatchActivatePricingRules(string, IEnumerable<string>, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/pricingRules/[PRICING_RULE]",
            };
            // Make the request
            BatchActivatePricingRulesResponse response = pricingRuleServiceClient.BatchActivatePricingRules(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchActivatePricingRulesAsync</summary>
        public async Task BatchActivatePricingRulesAsync()
        {
            // Snippet: BatchActivatePricingRulesAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchActivatePricingRulesAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/pricingRules/[PRICING_RULE]",
            };
            // Make the request
            BatchActivatePricingRulesResponse response = await pricingRuleServiceClient.BatchActivatePricingRulesAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchActivatePricingRules</summary>
        public void BatchActivatePricingRulesResourceNames()
        {
            // Snippet: BatchActivatePricingRules(NetworkName, IEnumerable<PricingRuleName>, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<PricingRuleName> names = new PricingRuleName[]
            {
                PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
            };
            // Make the request
            BatchActivatePricingRulesResponse response = pricingRuleServiceClient.BatchActivatePricingRules(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchActivatePricingRulesAsync</summary>
        public async Task BatchActivatePricingRulesResourceNamesAsync()
        {
            // Snippet: BatchActivatePricingRulesAsync(NetworkName, IEnumerable<PricingRuleName>, CallSettings)
            // Additional: BatchActivatePricingRulesAsync(NetworkName, IEnumerable<PricingRuleName>, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<PricingRuleName> names = new PricingRuleName[]
            {
                PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
            };
            // Make the request
            BatchActivatePricingRulesResponse response = await pricingRuleServiceClient.BatchActivatePricingRulesAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchDeactivatePricingRules</summary>
        public void BatchDeactivatePricingRulesRequestObject()
        {
            // Snippet: BatchDeactivatePricingRules(BatchDeactivatePricingRulesRequest, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            BatchDeactivatePricingRulesRequest request = new BatchDeactivatePricingRulesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                PricingRuleNames =
                {
                    PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
                },
            };
            // Make the request
            BatchDeactivatePricingRulesResponse response = pricingRuleServiceClient.BatchDeactivatePricingRules(request);
            // End snippet
        }

        /// <summary>Snippet for BatchDeactivatePricingRulesAsync</summary>
        public async Task BatchDeactivatePricingRulesRequestObjectAsync()
        {
            // Snippet: BatchDeactivatePricingRulesAsync(BatchDeactivatePricingRulesRequest, CallSettings)
            // Additional: BatchDeactivatePricingRulesAsync(BatchDeactivatePricingRulesRequest, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchDeactivatePricingRulesRequest request = new BatchDeactivatePricingRulesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                PricingRuleNames =
                {
                    PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
                },
            };
            // Make the request
            BatchDeactivatePricingRulesResponse response = await pricingRuleServiceClient.BatchDeactivatePricingRulesAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchDeactivatePricingRules</summary>
        public void BatchDeactivatePricingRules()
        {
            // Snippet: BatchDeactivatePricingRules(string, IEnumerable<string>, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/pricingRules/[PRICING_RULE]",
            };
            // Make the request
            BatchDeactivatePricingRulesResponse response = pricingRuleServiceClient.BatchDeactivatePricingRules(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchDeactivatePricingRulesAsync</summary>
        public async Task BatchDeactivatePricingRulesAsync()
        {
            // Snippet: BatchDeactivatePricingRulesAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchDeactivatePricingRulesAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/pricingRules/[PRICING_RULE]",
            };
            // Make the request
            BatchDeactivatePricingRulesResponse response = await pricingRuleServiceClient.BatchDeactivatePricingRulesAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchDeactivatePricingRules</summary>
        public void BatchDeactivatePricingRulesResourceNames()
        {
            // Snippet: BatchDeactivatePricingRules(NetworkName, IEnumerable<PricingRuleName>, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<PricingRuleName> names = new PricingRuleName[]
            {
                PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
            };
            // Make the request
            BatchDeactivatePricingRulesResponse response = pricingRuleServiceClient.BatchDeactivatePricingRules(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchDeactivatePricingRulesAsync</summary>
        public async Task BatchDeactivatePricingRulesResourceNamesAsync()
        {
            // Snippet: BatchDeactivatePricingRulesAsync(NetworkName, IEnumerable<PricingRuleName>, CallSettings)
            // Additional: BatchDeactivatePricingRulesAsync(NetworkName, IEnumerable<PricingRuleName>, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<PricingRuleName> names = new PricingRuleName[]
            {
                PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
            };
            // Make the request
            BatchDeactivatePricingRulesResponse response = await pricingRuleServiceClient.BatchDeactivatePricingRulesAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchEnableTargetCpmPricingRules</summary>
        public void BatchEnableTargetCpmPricingRulesRequestObject()
        {
            // Snippet: BatchEnableTargetCpmPricingRules(BatchEnableTargetCpmPricingRulesRequest, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            BatchEnableTargetCpmPricingRulesRequest request = new BatchEnableTargetCpmPricingRulesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                PricingRuleNames =
                {
                    PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
                },
            };
            // Make the request
            BatchEnableTargetCpmPricingRulesResponse response = pricingRuleServiceClient.BatchEnableTargetCpmPricingRules(request);
            // End snippet
        }

        /// <summary>Snippet for BatchEnableTargetCpmPricingRulesAsync</summary>
        public async Task BatchEnableTargetCpmPricingRulesRequestObjectAsync()
        {
            // Snippet: BatchEnableTargetCpmPricingRulesAsync(BatchEnableTargetCpmPricingRulesRequest, CallSettings)
            // Additional: BatchEnableTargetCpmPricingRulesAsync(BatchEnableTargetCpmPricingRulesRequest, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            BatchEnableTargetCpmPricingRulesRequest request = new BatchEnableTargetCpmPricingRulesRequest
            {
                ParentAsNetworkName = NetworkName.FromNetworkCode("[NETWORK_CODE]"),
                PricingRuleNames =
                {
                    PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
                },
            };
            // Make the request
            BatchEnableTargetCpmPricingRulesResponse response = await pricingRuleServiceClient.BatchEnableTargetCpmPricingRulesAsync(request);
            // End snippet
        }

        /// <summary>Snippet for BatchEnableTargetCpmPricingRules</summary>
        public void BatchEnableTargetCpmPricingRules()
        {
            // Snippet: BatchEnableTargetCpmPricingRules(string, IEnumerable<string>, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/pricingRules/[PRICING_RULE]",
            };
            // Make the request
            BatchEnableTargetCpmPricingRulesResponse response = pricingRuleServiceClient.BatchEnableTargetCpmPricingRules(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchEnableTargetCpmPricingRulesAsync</summary>
        public async Task BatchEnableTargetCpmPricingRulesAsync()
        {
            // Snippet: BatchEnableTargetCpmPricingRulesAsync(string, IEnumerable<string>, CallSettings)
            // Additional: BatchEnableTargetCpmPricingRulesAsync(string, IEnumerable<string>, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            string parent = "networks/[NETWORK_CODE]";
            IEnumerable<string> names = new string[]
            {
                "networks/[NETWORK_CODE]/pricingRules/[PRICING_RULE]",
            };
            // Make the request
            BatchEnableTargetCpmPricingRulesResponse response = await pricingRuleServiceClient.BatchEnableTargetCpmPricingRulesAsync(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchEnableTargetCpmPricingRules</summary>
        public void BatchEnableTargetCpmPricingRulesResourceNames()
        {
            // Snippet: BatchEnableTargetCpmPricingRules(NetworkName, IEnumerable<PricingRuleName>, CallSettings)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = PricingRuleServiceClient.Create();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<PricingRuleName> names = new PricingRuleName[]
            {
                PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
            };
            // Make the request
            BatchEnableTargetCpmPricingRulesResponse response = pricingRuleServiceClient.BatchEnableTargetCpmPricingRules(parent, names);
            // End snippet
        }

        /// <summary>Snippet for BatchEnableTargetCpmPricingRulesAsync</summary>
        public async Task BatchEnableTargetCpmPricingRulesResourceNamesAsync()
        {
            // Snippet: BatchEnableTargetCpmPricingRulesAsync(NetworkName, IEnumerable<PricingRuleName>, CallSettings)
            // Additional: BatchEnableTargetCpmPricingRulesAsync(NetworkName, IEnumerable<PricingRuleName>, CancellationToken)
            // Create client
            PricingRuleServiceClient pricingRuleServiceClient = await PricingRuleServiceClient.CreateAsync();
            // Initialize request argument(s)
            NetworkName parent = NetworkName.FromNetworkCode("[NETWORK_CODE]");
            IEnumerable<PricingRuleName> names = new PricingRuleName[]
            {
                PricingRuleName.FromNetworkCodePricingRule("[NETWORK_CODE]", "[PRICING_RULE]"),
            };
            // Make the request
            BatchEnableTargetCpmPricingRulesResponse response = await pricingRuleServiceClient.BatchEnableTargetCpmPricingRulesAsync(parent, names);
            // End snippet
        }
    }
}
