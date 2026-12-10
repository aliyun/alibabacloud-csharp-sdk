// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class GetTestObjectShrinkRequest : TeaModel {
        /// <summary>
        /// <para>请求 current_object 所选目标类型的功能覆盖与最近可见终态测试摘要。</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeOverviewMetrics")]
        [Validation(Required=false)]
        public bool? IncludeOverviewMetrics { get; set; }

        /// <summary>
        /// <para>测试对象引用。可从 ListTestObjects 获取。查询当前对象时使用类型和 ID，引用智能体快照时同时提供版本和摘要。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TestObjectRef")]
        [Validation(Required=false)]
        public string TestObjectRefShrink { get; set; }

        /// <summary>
        /// <para>工作空间 ID。使用目标工作空间的标识，可从 ListWorkspaces 的返回结果获取。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>de608ced-5ecb-5e84-bb6a-ce3147af80f9</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
