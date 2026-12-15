// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class GetAnalyzedResourceResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E50DF194-4173-5ECF-A2C1-EB2BF7C54868</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of the analyzed resource.</para>
        /// </summary>
        [NameInMap("Resource")]
        [Validation(Required=false)]
        public GetAnalyzedResourceResponseBodyResource Resource { get; set; }
        public class GetAnalyzedResourceResponseBodyResource : TeaModel {
            /// <summary>
            /// <para>The list of actions that external principals are allowed to perform on the resource. This parameter is returned only when an external access finding exists for the resource.</para>
            /// </summary>
            [NameInMap("Actions")]
            [Validation(Required=false)]
            public List<string> Actions { get; set; }

            /// <summary>
            /// <para>The time when the resource was last analyzed. The time is in ISO 8601 format in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-19T08:02:36Z</para>
            /// </summary>
            [NameInMap("AnalyzedTime")]
            [Validation(Required=false)]
            public string AnalyzedTime { get; set; }

            /// <summary>
            /// <para>The time when the finding for the resource was created. The time is in ISO 8601 format in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-18T14:04:55Z</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public string CreatedTime { get; set; }

            /// <summary>
            /// <para>The reason for the analysis error, if an error occurred during analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACCESS_DENIED</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public string Error { get; set; }

            /// <summary>
            /// <para>Indicates whether all external access is allowed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsPublic")]
            [Validation(Required=false)]
            public bool? IsPublic { get; set; }

            /// <summary>
            /// <para>The resource ARN.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ram::1944809621972557:role/testrole</para>
            /// </summary>
            [NameInMap("ResourceArn")]
            [Validation(Required=false)]
            public string ResourceArn { get; set; }

            /// <summary>
            /// <para>The ID of the account that owns the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1944809621972557</para>
            /// </summary>
            [NameInMap("ResourceOwnerAccount")]
            [Validation(Required=false)]
            public string ResourceOwnerAccount { get; set; }

            /// <summary>
            /// <para>The resource type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACS::RAM::Role</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The exposure paths. This parameter has a value only when the resource type is OSS Bucket.</para>
            /// </summary>
            [NameInMap("SourceTypes")]
            [Validation(Required=false)]
            public List<string> SourceTypes { get; set; }

            /// <summary>
            /// <para>The current status of the finding generated from the analyzed resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The time when the finding for the resource was updated. The time is in ISO 8601 format in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-19T08:02:36Z</para>
            /// </summary>
            [NameInMap("UpdatedTime")]
            [Validation(Required=false)]
            public string UpdatedTime { get; set; }

        }

    }

}
