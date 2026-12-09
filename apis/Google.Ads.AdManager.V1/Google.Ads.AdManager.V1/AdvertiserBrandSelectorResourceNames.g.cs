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

#pragma warning disable CS8981
using gax = Google.Api.Gax;

namespace Google.Ads.AdManager.V1
{
    public partial class AdvertiserBrandSelector
    {
        /// <summary>
        /// <see cref="ExchangeAdvertiserName"/>-typed view over the <see cref="ExchangeAdvertiser"/> resource name
        /// property.
        /// </summary>
        public ExchangeAdvertiserName ExchangeAdvertiserAsExchangeAdvertiserName
        {
            get => string.IsNullOrEmpty(ExchangeAdvertiser) ? null : ExchangeAdvertiserName.Parse(ExchangeAdvertiser, allowUnparsed: true);
            set => ExchangeAdvertiser = value?.ToString() ?? "";
        }

        /// <summary>
        /// <see cref="ExchangeBrandName"/>-typed view over the <see cref="ExchangeBrands"/> resource name property.
        /// </summary>
        public gax::ResourceNameList<ExchangeBrandName> ExchangeBrandsAsExchangeBrandNames
        {
            get => new gax::ResourceNameList<ExchangeBrandName>(ExchangeBrands, s => string.IsNullOrEmpty(s) ? null : ExchangeBrandName.Parse(s, allowUnparsed: true));
        }
    }
}
