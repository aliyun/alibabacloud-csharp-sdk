// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListTestObjectFeaturesResponseBody : TeaModel {
        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListTestObjectFeaturesResponseBodyData Data { get; set; }
        public class ListTestObjectFeaturesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("CatalogRevision")]
            [Validation(Required=false)]
            public long? CatalogRevision { get; set; }

            /// <summary>
            /// <para>missing 表示对象尚无地图。current、stale、invalidated 表示已有地图的来源状态；empty、rebuild_required、unknown 分别表示空地图、需要重建、无法核验。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("FeatureMapStatus")]
            [Validation(Required=false)]
            public string FeatureMapStatus { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("HasMore")]
            [Validation(Required=false)]
            public bool? HasMore { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListTestObjectFeaturesResponseBodyDataItems> Items { get; set; }
            public class ListTestObjectFeaturesResponseBodyDataItems : TeaModel {
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>功能目录中的模块 UUID。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("ModuleId")]
                [Validation(Required=false)]
                public string ModuleId { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Position")]
                [Validation(Required=false)]
                public long? Position { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Revision")]
                [Validation(Required=false)]
                public long? Revision { get; set; }

                /// <summary>
                /// <para>当前对象目标类型下的功能适用范围。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("TargetScope")]
                [Validation(Required=false)]
                public ListTestObjectFeaturesResponseBodyDataItemsTargetScope TargetScope { get; set; }
                public class ListTestObjectFeaturesResponseBodyDataItemsTargetScope : TeaModel {
                    [NameInMap("Apis")]
                    [Validation(Required=false)]
                    public List<ListTestObjectFeaturesResponseBodyDataItemsTargetScopeApis> Apis { get; set; }
                    public class ListTestObjectFeaturesResponseBodyDataItemsTargetScopeApis : TeaModel {
                        [NameInMap("AccessConfigKey")]
                        [Validation(Required=false)]
                        public string AccessConfigKey { get; set; }

                        [NameInMap("ConfigId")]
                        [Validation(Required=false)]
                        public string ConfigId { get; set; }

                        [NameInMap("DocumentedOnly")]
                        [Validation(Required=false)]
                        public bool? DocumentedOnly { get; set; }

                        /// <summary>
                        /// <para>This parameter is required.</para>
                        /// </summary>
                        [NameInMap("Method")]
                        [Validation(Required=false)]
                        public string Method { get; set; }

                        [NameInMap("OperationId")]
                        [Validation(Required=false)]
                        public string OperationId { get; set; }

                        /// <summary>
                        /// <para>This parameter is required.</para>
                        /// </summary>
                        [NameInMap("Path")]
                        [Validation(Required=false)]
                        public string Path { get; set; }

                        /// <summary>
                        /// <para>对象下活动测试目标 UUID。</para>
                        /// </summary>
                        [NameInMap("TargetId")]
                        [Validation(Required=false)]
                        public string TargetId { get; set; }

                    }

                    [NameInMap("ConfigIds")]
                    [Validation(Required=false)]
                    public List<string> ConfigIds { get; set; }

                    [NameInMap("Scenarios")]
                    [Validation(Required=false)]
                    public List<ListTestObjectFeaturesResponseBodyDataItemsTargetScopeScenarios> Scenarios { get; set; }
                    public class ListTestObjectFeaturesResponseBodyDataItemsTargetScopeScenarios : TeaModel {
                        [NameInMap("Constraints")]
                        [Validation(Required=false)]
                        public List<string> Constraints { get; set; }

                        [NameInMap("Expected")]
                        [Validation(Required=false)]
                        public string Expected { get; set; }

                        /// <summary>
                        /// <para>This parameter is required.</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>This parameter is required.</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        [NameInMap("Operations")]
                        [Validation(Required=false)]
                        public List<ListTestObjectFeaturesResponseBodyDataItemsTargetScopeScenariosOperations> Operations { get; set; }
                        public class ListTestObjectFeaturesResponseBodyDataItemsTargetScopeScenariosOperations : TeaModel {
                            [NameInMap("AccessConfigKey")]
                            [Validation(Required=false)]
                            public string AccessConfigKey { get; set; }

                            [NameInMap("ConfigId")]
                            [Validation(Required=false)]
                            public string ConfigId { get; set; }

                            [NameInMap("DocumentedOnly")]
                            [Validation(Required=false)]
                            public bool? DocumentedOnly { get; set; }

                            /// <summary>
                            /// <para>This parameter is required.</para>
                            /// </summary>
                            [NameInMap("Method")]
                            [Validation(Required=false)]
                            public string Method { get; set; }

                            [NameInMap("OperationId")]
                            [Validation(Required=false)]
                            public string OperationId { get; set; }

                            /// <summary>
                            /// <para>This parameter is required.</para>
                            /// </summary>
                            [NameInMap("Path")]
                            [Validation(Required=false)]
                            public string Path { get; set; }

                            /// <summary>
                            /// <para>对象下活动测试目标 UUID。</para>
                            /// </summary>
                            [NameInMap("TargetId")]
                            [Validation(Required=false)]
                            public string TargetId { get; set; }

                        }

                        [NameInMap("RequiredAssertions")]
                        [Validation(Required=false)]
                        public List<string> RequiredAssertions { get; set; }

                    }

                    [NameInMap("TargetIds")]
                    [Validation(Required=false)]
                    public List<string> TargetIds { get; set; }

                }

            }

            /// <summary>
            /// <para>本页最多返回的条数，默认 20。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Modules")]
            [Validation(Required=false)]
            public List<ListTestObjectFeaturesResponseBodyDataModules> Modules { get; set; }
            public class ListTestObjectFeaturesResponseBodyDataModules : TeaModel {
                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                [NameInMap("ParentModuleId")]
                [Validation(Required=false)]
                public string ParentModuleId { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Position")]
                [Validation(Required=false)]
                public long? Position { get; set; }

            }

            /// <summary>
            /// <para>同一 Action 和筛选条件下上一页返回的游标。</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
