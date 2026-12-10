// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetTestObjectCaseResponseBody : TeaModel {
        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetTestObjectCaseResponseBodyData Data { get; set; }
        public class GetTestObjectCaseResponseBodyData : TeaModel {
            /// <summary>
            /// <para>该固定用例版本的已验证引用。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("CaseRef")]
            [Validation(Required=false)]
            public GetTestObjectCaseResponseBodyDataCaseRef CaseRef { get; set; }
            public class GetTestObjectCaseResponseBodyDataCaseRef : TeaModel {
                /// <summary>
                /// <para>对象管理用例的数值 ID。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("CaseId")]
                [Validation(Required=false)]
                public long? CaseId { get; set; }

                /// <summary>
                /// <para>不可变用例版本号。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("CaseVersion")]
                [Validation(Required=false)]
                public long? CaseVersion { get; set; }

                /// <summary>
                /// <para>该用例版本的 SHA-256 内容摘要。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("ContentDigest")]
                [Validation(Required=false)]
                public string ContentDigest { get; set; }

                /// <summary>
                /// <para>保存用例正文的固定 Git 提交。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("GitCommit")]
                [Validation(Required=false)]
                public string GitCommit { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("GitPath")]
                [Validation(Required=false)]
                public string GitPath { get; set; }

                /// <summary>
                /// <para>已授权工作空间 UUID。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("WorkspaceId")]
                [Validation(Required=false)]
                public string WorkspaceId { get; set; }

            }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Content")]
            [Validation(Required=false)]
            public GetTestObjectCaseResponseBodyDataContent Content { get; set; }
            public class GetTestObjectCaseResponseBodyDataContent : TeaModel {
                [NameInMap("Expect")]
                [Validation(Required=false)]
                public object Expect { get; set; }

                [NameInMap("Input")]
                [Validation(Required=false)]
                public object Input { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Parameters")]
                [Validation(Required=false)]
                public Dictionary<string, object> Parameters { get; set; }

                /// <summary>
                /// <para>用例正文内的相对脚本引用。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("ScriptRefs")]
                [Validation(Required=false)]
                public List<string> ScriptRefs { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Steps")]
                [Validation(Required=false)]
                public List<Dictionary<string, object>> Steps { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("UnitTests")]
                [Validation(Required=false)]
                public List<Dictionary<string, object>> UnitTests { get; set; }

            }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>该固定版本已记录的功能设计关联，空数组表示无可见关联。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("DesignFeatures")]
            [Validation(Required=false)]
            public List<GetTestObjectCaseResponseBodyDataDesignFeatures> DesignFeatures { get; set; }
            public class GetTestObjectCaseResponseBodyDataDesignFeatures : TeaModel {
                /// <summary>
                /// <para>功能目前所在的模块，归档时省略。</para>
                /// </summary>
                [NameInMap("CurrentModuleId")]
                [Validation(Required=false)]
                public string CurrentModuleId { get; set; }

                /// <summary>
                /// <para>功能目录中的真实功能 UUID。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("FeatureId")]
                [Validation(Required=false)]
                public string FeatureId { get; set; }

                /// <summary>
                /// <para>用例版本与功能的显式关联来源。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("RelationSource")]
                [Validation(Required=false)]
                public string RelationSource { get; set; }

            }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public string Priority { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
