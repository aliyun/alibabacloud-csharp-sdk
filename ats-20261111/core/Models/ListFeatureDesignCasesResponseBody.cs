// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListFeatureDesignCasesResponseBody : TeaModel {
        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListFeatureDesignCasesResponseBodyData Data { get; set; }
        public class ListFeatureDesignCasesResponseBodyData : TeaModel {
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
            public List<ListFeatureDesignCasesResponseBodyDataItems> Items { get; set; }
            public class ListFeatureDesignCasesResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>该固定用例版本的已验证引用。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("CaseRef")]
                [Validation(Required=false)]
                public ListFeatureDesignCasesResponseBodyDataItemsCaseRef CaseRef { get; set; }
                public class ListFeatureDesignCasesResponseBodyDataItemsCaseRef : TeaModel {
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
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>功能目录中的真实功能 UUID。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("FeatureId")]
                [Validation(Required=false)]
                public string FeatureId { get; set; }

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
                /// <para>用例版本与功能的显式关联来源。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("RelationSource")]
                [Validation(Required=false)]
                public string RelationSource { get; set; }

                /// <summary>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>本页最多返回的条数，默认 20。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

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
