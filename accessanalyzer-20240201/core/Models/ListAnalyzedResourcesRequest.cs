// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class ListAnalyzedResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The analyzer name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MyAnalyzer</para>
        /// </summary>
        [NameInMap("AnalyzerName")]
        [Validation(Required=false)]
        public string AnalyzerName { get; set; }

        /// <summary>
        /// <para>The maximum resource count to return in a single request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Leave this parameter empty for the first request. For subsequent requests, use the NextToken value returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpbmRleCI6IjIifQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The resource type supported by the analyzer. You can use this parameter to filter resources by type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACS::OSS::Bucket</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
