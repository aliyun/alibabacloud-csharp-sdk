// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class CreateSessionRequest : TeaModel {
        /// <summary>
        /// <para>调用方为每次新建生成的幂等标识，1–128 个字符，禁止 U+0000–U+001F 和 U+007F。同一次创建重试须沿用。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>create-login-001</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>会话的新任务使用的模型档位。省略时采用当前部署的默认档位。</para>
        /// 
        /// <b>Example:</b>
        /// <para>fast</para>
        /// </summary>
        [NameInMap("ModelTier")]
        [Validation(Required=false)]
        public string ModelTier { get; set; }

        /// <summary>
        /// <para>模型档位下的思考选项。省略时采用该档默认值，可用组合由当前部署决定。</para>
        /// 
        /// <b>Example:</b>
        /// <para>high</para>
        /// </summary>
        [NameInMap("ThinkingOption")]
        [Validation(Required=false)]
        public string ThinkingOption { get; set; }

        /// <summary>
        /// <para>用户输入的非空白会话标题。创建时省略则采用默认标题。</para>
        /// 
        /// <b>Example:</b>
        /// <para>登录测试</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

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
