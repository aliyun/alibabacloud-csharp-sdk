// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetTestObjectCaseShrinkRequest : TeaModel {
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
        /// </summary>
        [NameInMap("ContentDigest")]
        [Validation(Required=false)]
        public string ContentDigest { get; set; }

        /// <summary>
        /// <para>ListTestObjects 或 GetTestObject 返回的 current_object 引用。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TestObjectRef")]
        [Validation(Required=false)]
        public string TestObjectRefShrink { get; set; }

        /// <summary>
        /// <para>已授权工作空间 UUID。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
