// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class ListAuthorizedAgentsResponseBody : TeaModel {
        /// <summary>
        /// <para>The agent names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;weather&quot;]</para>
        /// </summary>
        [NameInMap("agentNames")]
        [Validation(Required=false)]
        public List<string> AgentNames { get; set; }

        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>与 agentNames 同序的授权数字员工展示信息</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListAuthorizedAgentsResponseBodyItems> Items { get; set; }
        public class ListAuthorizedAgentsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>头像地址，未配置或有歧义时返回空字符串</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/avatar.png">https://example.com/avatar.png</a></para>
            /// </summary>
            [NameInMap("avatarUrl")]
            [Validation(Required=false)]
            public string AvatarUrl { get; set; }

            /// <summary>
            /// <para>展示名，缺失或有歧义时返回技术名</para>
            /// 
            /// <b>Example:</b>
            /// <para>销售助手</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>数字员工技术名</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales</para>
            /// </summary>
            [NameInMap("operatingObjectName")]
            [Validation(Required=false)]
            public string OperatingObjectName { get; set; }

        }

        /// <summary>
        /// <para>The status code description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ok</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
