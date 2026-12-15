// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class ListFindingsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of findings.</para>
        /// </summary>
        [NameInMap("Findings")]
        [Validation(Required=false)]
        public List<ListFindingsResponseBodyFindings> Findings { get; set; }
        public class ListFindingsResponseBodyFindings : TeaModel {
            /// <summary>
            /// <para>The time when the resource was last analyzed. The time is in ISO 8601 format in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-02-15T08:30:00Z</para>
            /// </summary>
            [NameInMap("AnalyzedTime")]
            [Validation(Required=false)]
            public string AnalyzedTime { get; set; }

            /// <summary>
            /// <para>The time when the finding was created. The time is in ISO 8601 format in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-02-10T06:00:00Z</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public string CreatedTime { get; set; }

            /// <summary>
            /// <para>The error message during analysis. This value is empty if no error occurred.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACCESS_DENIED</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public string Error { get; set; }

            /// <summary>
            /// <para>The type of the finding.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ExternalAccess</para>
            /// </summary>
            [NameInMap("FindingType")]
            [Validation(Required=false)]
            public string FindingType { get; set; }

            /// <summary>
            /// <para>The unique identifier of the finding.</para>
            /// 
            /// <b>Example:</b>
            /// <para>53218979-82fe-476d-bba5-09879ef24b66</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud Resource Name (ARN) of the analyzed resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:oss:oss-cn-hangzhou:1234567890:my-bucket</para>
            /// </summary>
            [NameInMap("ResourceArn")]
            [Validation(Required=false)]
            public string ResourceArn { get; set; }

            /// <summary>
            /// <para>The account ID that owns the analyzed resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890</para>
            /// </summary>
            [NameInMap("ResourceOwnerAccount")]
            [Validation(Required=false)]
            public string ResourceOwnerAccount { get; set; }

            /// <summary>
            /// <para>The type of the analyzed resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACS::RAM::Role</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The status of the finding. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Active: Active.</description></item>
            /// <item><description>Resolved: Resolved.</description></item>
            /// <item><description>Archived: Archived.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The time when the finding was last updated. The time is in ISO 8601 format in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-02-15T08:30:00Z</para>
            /// </summary>
            [NameInMap("UpdatedTime")]
            [Validation(Required=false)]
            public string UpdatedTime { get; set; }

        }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpbmRleCI6IjIifQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-7890-ABCD-EF1234567890</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
