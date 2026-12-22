// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GetDerivedIndexOptionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. If the request fails, check this code together with Message to troubleshoot parameter, permission, or business validation errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The available options for creating a derived metric under the current atomic metric and statistical period.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetDerivedIndexOptionsResponseBodyData Data { get; set; }
        public class GetDerivedIndexOptionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The candidate items grouped by source atomic metric. A native atomic metric corresponds to itself. A derived atomic metric must be configured separately for each source. Do not reuse candidate items across sources.</para>
            /// </summary>
            [NameInMap("Parents")]
            [Validation(Required=false)]
            public List<GetDerivedIndexOptionsResponseBodyDataParents> Parents { get; set; }
            public class GetDerivedIndexOptionsResponseBodyDataParents : TeaModel {
                /// <summary>
                /// <para>The ID of the source atomic metric in this group. Specify this value in Parents[].AtomicIndexId when creating or updating a derived metric. The source ID of a derived atomic metric may differ from the query input parameter.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223528</para>
                /// </summary>
                [NameInMap("AtomicIndexId")]
                [Validation(Required=false)]
                public long? AtomicIndexId { get; set; }

                /// <summary>
                /// <para>The available business conditions for this source. Select at most one condition when filtering is required. If the list is empty, omit BizConditionId for this source.</para>
                /// </summary>
                [NameInMap("BizConditions")]
                [Validation(Required=false)]
                public List<GetDerivedIndexOptionsResponseBodyDataParentsBizConditions> BizConditions { get; set; }
                public class GetDerivedIndexOptionsResponseBodyDataParentsBizConditions : TeaModel {
                    /// <summary>
                    /// <para>The ID of the business condition in this group. Specify this value in BizConditionId of the corresponding Parents element.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223532</para>
                    /// </summary>
                    [NameInMap("BizConditionId")]
                    [Validation(Required=false)]
                    public long? BizConditionId { get; set; }

                    /// <summary>
                    /// <para>The Chinese name of the business condition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Edit c21c3ac0ax</para>
                    /// </summary>
                    [NameInMap("DisplayName")]
                    [Validation(Required=false)]
                    public string DisplayName { get; set; }

                    /// <summary>
                    /// <para>The English name of the business condition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c21c3ac0ax</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The available dimensions and statistical paths for this source. You do not need to select a dimension for full-table statistics. The dimensions and roles selected for each source must be consistent.</para>
                /// </summary>
                [NameInMap("Dimensions")]
                [Validation(Required=false)]
                public List<GetDerivedIndexOptionsResponseBodyDataParentsDimensions> Dimensions { get; set; }
                public class GetDerivedIndexOptionsResponseBodyDataParentsDimensions : TeaModel {
                    /// <summary>
                    /// <para>The Chinese name of the dimension.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Joint debugging c21c3ac0an</para>
                    /// </summary>
                    [NameInMap("DisplayName")]
                    [Validation(Required=false)]
                    public string DisplayName { get; set; }

                    /// <summary>
                    /// <para>The model ID of the candidate dimension. Use this ID together with the selected path and role under this dimension.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("ModelId")]
                    [Validation(Required=false)]
                    public long? ModelId { get; set; }

                    /// <summary>
                    /// <para>The English name of the dimension.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dim_c21c3ac0an</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The available statistical paths for this dimension. Select one record and use Path and Role as a group. Do not concatenate them manually or mix roles from different paths.</para>
                    /// </summary>
                    [NameInMap("Paths")]
                    [Validation(Required=false)]
                    public List<GetDerivedIndexOptionsResponseBodyDataParentsDimensionsPaths> Paths { get; set; }
                    public class GetDerivedIndexOptionsResponseBodyDataParentsDimensionsPaths : TeaModel {
                        /// <summary>
                        /// <para>The original value of the statistical path. Pass this value as is to the Path parameter of the corresponding source and dimension.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>fct_c21c3ac0af.dim_c21c3ac0an</para>
                        /// </summary>
                        [NameInMap("Path")]
                        [Validation(Required=false)]
                        public string Path { get; set; }

                        /// <summary>
                        /// <para>The English name of the dimension role. If the selected path has a role, pass this value as is to the Role parameter.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>dim_c21c3ac0an</para>
                        /// </summary>
                        [NameInMap("Role")]
                        [Validation(Required=false)]
                        public string Role { get; set; }

                        /// <summary>
                        /// <para>The Chinese name of the dimension role. This value is for display purposes only and cannot be used as the Role parameter.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Associated common dimension</para>
                        /// </summary>
                        [NameInMap("RoleDisplayName")]
                        [Validation(Required=false)]
                        public string RoleDisplayName { get; set; }

                    }

                }

                /// <summary>
                /// <para>The Chinese name of the source atomic metric.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Edit c21c3ac0aa</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The English name of the source atomic metric.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aa</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

        }

        /// <summary>
        /// <para>The HTTP status code of the request. The business success depends on the Success field and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result message of the request. If the request fails, check this message together with Code and RequestId to locate the issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The trace ID of the request. Provide this value when troubleshooting API errors. Do not use it as a model ID or an asynchronous query credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. If the value is false, check Code and Message. If the value is true, read Data.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
