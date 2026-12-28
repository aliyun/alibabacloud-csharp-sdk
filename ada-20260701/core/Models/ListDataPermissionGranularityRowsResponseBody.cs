// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListDataPermissionGranularityRowsResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the permission granularity corresponding to the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpgran_01j8example001</para>
        /// </summary>
        [NameInMap("GranularityId")]
        [Validation(Required=false)]
        public string GranularityId { get; set; }

        /// <summary>
        /// <para>The full name of the managed authorization table in the current database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ada_security.perm_dpgran_01j8example001</para>
        /// </summary>
        [NameInMap("ManagedTableName")]
        [Validation(Required=false)]
        public string ManagedTableName { get; set; }

        /// <summary>
        /// <para>The actual number of entries per page used in the current paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The opaque token used to query the next page. An empty string indicates the last page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjIwfQ</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used to associate the request with server logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Each item includes customer_user_id, matched_principals, dimensions, remark, last_request_id, and updated_at_ms.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;CustomerUserId&quot;:&quot;emp_001&quot;,&quot;MatchedPrincipals&quot;:[{&quot;PrincipalType&quot;:&quot;User&quot;,&quot;PrincipalId&quot;:&quot;ada-1000000000000001&quot;,&quot;DisplayName&quot;:&quot;张三&quot;}],&quot;Dimensions&quot;:{&quot;region_code&quot;:&quot;华东&quot;,&quot;brand_id&quot;:1001},&quot;Remark&quot;:&quot;华东大区门店授权&quot;,&quot;LastRequestId&quot;:&quot;0A1B2C3D-4E5F-6789-ABCD-EF0123456789&quot;,&quot;UpdatedAtMs&quot;:1788332400000}]</para>
        /// </summary>
        [NameInMap("Rows")]
        [Validation(Required=false)]
        public List<ListDataPermissionGranularityRowsResponseBodyRows> Rows { get; set; }
        public class ListDataPermissionGranularityRowsResponseBodyRows : TeaModel {
            /// <summary>
            /// <para>The identifier of the business system user to which the authorization row belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>emp_001</para>
            /// </summary>
            [NameInMap("CustomerUserId")]
            [Validation(Required=false)]
            public string CustomerUserId { get; set; }

            /// <summary>
            /// <para>The dynamic key-value pairs with the dimension code as the key and the dimension authorization value (text or 64-bit integer) as the value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;region_code&quot;:&quot;华东&quot;,&quot;brand_id&quot;:1001}</para>
            /// </summary>
            [NameInMap("Dimensions")]
            [Validation(Required=false)]
            public Dictionary<string, object> Dimensions { get; set; }

            /// <summary>
            /// <para>The request ID when the authorization row was last written.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
            /// </summary>
            [NameInMap("LastRequestId")]
            [Validation(Required=false)]
            public string LastRequestId { get; set; }

            /// <summary>
            /// <para>The list of summaries of ADA members that have established identity mappings with the business system user ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;PrincipalType&quot;:&quot;User&quot;,&quot;PrincipalId&quot;:&quot;ada-1000000000000001&quot;,&quot;DisplayName&quot;:&quot;张三&quot;}]</para>
            /// </summary>
            [NameInMap("MatchedPrincipals")]
            [Validation(Required=false)]
            public List<ListDataPermissionGranularityRowsResponseBodyRowsMatchedPrincipals> MatchedPrincipals { get; set; }
            public class ListDataPermissionGranularityRowsResponseBodyRowsMatchedPrincipals : TeaModel {
                /// <summary>
                /// <para>The display name of the member.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhang San</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The stable principal_id of the member in ADA.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ada-1000000000000001</para>
                /// </summary>
                [NameInMap("PrincipalId")]
                [Validation(Required=false)]
                public string PrincipalId { get; set; }

                /// <summary>
                /// <para>The principal type of the member. Valid values: User, RamRole.</para>
                /// 
                /// <b>Example:</b>
                /// <para>User</para>
                /// </summary>
                [NameInMap("PrincipalType")]
                [Validation(Required=false)]
                public string PrincipalType { get; set; }

            }

            /// <summary>
            /// <para>The descriptive text used for display and search positioning, which is not involved in row-level filtering of the data table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Store authorization for the East China region</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The last update time of the authorization row, in the UNIX millisecond timestamp format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1788332400000</para>
            /// </summary>
            [NameInMap("UpdatedAtMs")]
            [Validation(Required=false)]
            public long? UpdatedAtMs { get; set; }

        }

        /// <summary>
        /// <para>The array of permission dimension definitions for the granularity, including key, label, data_type, and allow_wildcard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Key&quot;:&quot;region_code&quot;,&quot;Label&quot;:&quot;销售大区&quot;,&quot;DataType&quot;:&quot;text&quot;,&quot;AllowWildcard&quot;:true},{&quot;Key&quot;:&quot;brand_id&quot;,&quot;Label&quot;:&quot;品牌编号&quot;,&quot;DataType&quot;:&quot;bigint&quot;,&quot;AllowWildcard&quot;:false}]</para>
        /// </summary>
        [NameInMap("Slots")]
        [Validation(Required=false)]
        public List<ListDataPermissionGranularityRowsResponseBodySlots> Slots { get; set; }
        public class ListDataPermissionGranularityRowsResponseBodySlots : TeaModel {
            /// <summary>
            /// <para>Specifies whether to allow the use of * to wildcard all values. This can be enabled only for dimensions of the text type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("AllowWildcard")]
            [Validation(Required=false)]
            public bool? AllowWildcard { get; set; }

            /// <summary>
            /// <para>The data type of the dimension column. Valid values: text, bigint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>text</para>
            /// </summary>
            [NameInMap("DataType")]
            [Validation(Required=false)]
            public string DataType { get; set; }

            /// <summary>
            /// <para>The name of the dimension column in the managed authorization table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>region_code</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The Chinese name of the dimension for display purposes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>销售大区</para>
            /// </summary>
            [NameInMap("Label")]
            [Validation(Required=false)]
            public string Label { get; set; }

        }

        /// <summary>
        /// <para>The total number of authorization data entries that match the current filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
