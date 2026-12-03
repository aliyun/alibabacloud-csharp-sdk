// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListTestObjectsRequest : TeaModel {
        /// <summary>
        /// <para>关键词。</para>
        /// 
        /// <b>Example:</b>
        /// <para>登录</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>单页最多返回的记录数。</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>分页令牌。继续查询时沿用上一页返回的值，并保持筛选条件一致。</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJwYWdlIjoyfQ</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>测试对象所属类型，用于区分 Web 应用、服务、智能体或技能。</para>
        /// 
        /// <b>Example:</b>
        /// <para>web_app</para>
        /// </summary>
        [NameInMap("ObjectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>测试对象引用类型。current_object 表示当前对象，agent_snapshot 表示指定版本的智能体快照。</para>
        /// 
        /// <b>Example:</b>
        /// <para>current_object</para>
        /// </summary>
        [NameInMap("RefType")]
        [Validation(Required=false)]
        public string RefType { get; set; }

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
