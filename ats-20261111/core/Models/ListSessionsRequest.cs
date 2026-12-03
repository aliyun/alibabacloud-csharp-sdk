// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListSessionsRequest : TeaModel {
        /// <summary>
        /// <para>false 列出未归档会话。true 列出归档会话。后续页沿用原筛选条件。</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Archived")]
        [Validation(Required=false)]
        public bool? Archived { get; set; }

        /// <summary>
        /// <para>按用户提供的标题关键字筛选，最多 255 个字符。</para>
        /// 
        /// <b>Example:</b>
        /// <para>登录</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>调用方希望读取的单页条数，1–100，默认为 20。</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>上一页返回的不透明游标。首页省略，翻页时原样传回。</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJwYWdlIjoyfQ</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>从授权工作空间配置或 ListWorkspaces 取得的 UUID。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10508330-906a-4b02-94e8-665fe94085a1</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
