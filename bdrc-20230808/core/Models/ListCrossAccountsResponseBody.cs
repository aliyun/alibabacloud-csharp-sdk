// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class ListCrossAccountsResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListCrossAccountsResponseBodyData Data { get; set; }
        public class ListCrossAccountsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The response content.</para>
            /// </summary>
            [NameInMap("Content")]
            [Validation(Required=false)]
            public List<ListCrossAccountsResponseBodyDataContent> Content { get; set; }
            public class ListCrossAccountsResponseBodyDataContent : TeaModel {
                /// <summary>
                /// <para>The creation time. The value is a UNIX timestamp in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1773738311</para>
                /// </summary>
                [NameInMap("CreatedTime")]
                [Validation(Required=false)]
                public long? CreatedTime { get; set; }

                /// <summary>
                /// <para>The management mode.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MANUAL</para>
                /// </summary>
                [NameInMap("ManagementMode")]
                [Validation(Required=false)]
                public string ManagementMode { get; set; }

                /// <summary>
                /// <para>The ID of the parent target that triggers the automatic management of the current target. This parameter takes effect only when ManagementMode is set to AUTO.</para>
                /// 
                /// <b>Example:</b>
                /// <para>r-***</para>
                /// </summary>
                [NameInMap("ParentTargetId")]
                [Validation(Required=false)]
                public string ParentTargetId { get; set; }

                /// <summary>
                /// <para>The ID of the cross-account management target.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123***7890</para>
                /// </summary>
                [NameInMap("TargetId")]
                [Validation(Required=false)]
                public string TargetId { get; set; }

                /// <summary>
                /// <para>The type of the cross-account management target.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ACCOUNT</para>
                /// </summary>
                [NameInMap("TargetType")]
                [Validation(Required=false)]
                public string TargetType { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of results requested.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>The pagination token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eKDyCM0zFQ5op7jVMWmNNA==</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

            /// <summary>
            /// <para>The total number of results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5B2F09BF-CEBD-5A7E-AC01-E7F86169A5E5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
