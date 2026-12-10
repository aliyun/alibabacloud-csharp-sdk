// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListFeatureTestingReferencesRequest : TeaModel {
        /// <summary>
        /// <para>功能目录中的真实功能 UUID。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("FeatureId")]
        [Validation(Required=false)]
        public string FeatureId { get; set; }

        /// <summary>
        /// <para>本页最多返回的条数，默认 20。</para>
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

        /// <summary>
        /// <para>task_scope 读取已确认任务，execution 读取已持久化执行范围中的引用。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ReferenceType")]
        [Validation(Required=false)]
        public string ReferenceType { get; set; }

        /// <summary>
        /// <para>ListTestObjects 或 GetTestObject 返回的 current_object 引用。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TestObjectRef")]
        [Validation(Required=false)]
        public ListFeatureTestingReferencesRequestTestObjectRef TestObjectRef { get; set; }
        public class ListFeatureTestingReferencesRequestTestObjectRef : TeaModel {
            [NameInMap("Digest")]
            [Validation(Required=false)]
            public string Digest { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("ObjectType")]
            [Validation(Required=false)]
            public string ObjectType { get; set; }

            /// <summary>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("RefType")]
            [Validation(Required=false)]
            public string RefType { get; set; }

            [NameInMap("Revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

        }

        /// <summary>
        /// <para>已授权工作空间 UUID。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
