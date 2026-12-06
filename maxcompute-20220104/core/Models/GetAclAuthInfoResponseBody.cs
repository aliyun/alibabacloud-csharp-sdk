// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAclAuthInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The object permission check results and the total number of results.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetAclAuthInfoResponseBodyData Data { get; set; }
        public class GetAclAuthInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The page number of the results, which is fixed to 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of objects returned for this permission check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The list of permission check results for the specified objects.</para>
            /// </summary>
            [NameInMap("result")]
            [Validation(Required=false)]
            public List<GetAclAuthInfoResponseBodyDataResult> Result { get; set; }
            public class GetAclAuthInfoResponseBodyDataResult : TeaModel {
                /// <summary>
                /// <para>The operation to be checked. Valid values: SELECT and DESCRIBE.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT</para>
                /// </summary>
                [NameInMap("actionType")]
                [Validation(Required=false)]
                public string ActionType { get; set; }

                /// <summary>
                /// <para>Indicates whether the caller has the permissions for the specified operation. A value of true indicates that the caller is authorized. A value of false indicates that the caller is not authorized.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("isGranted")]
                [Validation(Required=false)]
                public bool? IsGranted { get; set; }

                /// <summary>
                /// <para>The name of the checked object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales_daily</para>
                /// </summary>
                [NameInMap("objectName")]
                [Validation(Required=false)]
                public string ObjectName { get; set; }

                /// <summary>
                /// <para>The object type to be checked. Valid values: TABLE, FUNCTION, and RESOURCE.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TABLE</para>
                /// </summary>
                [NameInMap("objectType")]
                [Validation(Required=false)]
                public string ObjectType { get; set; }

            }

            /// <summary>
            /// <para>The total number of results returned for this permission check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID, which can be used to locate server-side call logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EFAB5AA9-394A-5B28-81FB-A32F03C4DD13</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
