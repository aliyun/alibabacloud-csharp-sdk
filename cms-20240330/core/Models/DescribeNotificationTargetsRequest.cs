// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeNotificationTargetsRequest : TeaModel {
        /// <summary>
        /// <para>The channel address used to filter notification targets. When an address is provided, <c>channelType</c> must also be specified. Email channels use email addresses, SMS and call channels use phone numbers, and webhook channels use webhook URLs.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:ops@example.com">ops@example.com</a></para>
        /// </summary>
        [NameInMap("address")]
        [Validation(Required=false)]
        public string Address { get; set; }

        /// <summary>
        /// <para>The channel type used to filter notification targets. If not specified, both contacts and webhooks are queried. Valid values: <c>EMAIL</c> (email), <c>SMS</c> (text message), <c>CALL</c> (phone call), <c>WEBHOOK</c> (custom webhook), <c>DINGTALK</c> (DingTalk chatbot), <c>FEISHU</c> (Lark chatbot), <c>WECHAT</c> (WeCom chatbot), and <c>SLACK</c> (Slack).</para>
        /// 
        /// <b>Example:</b>
        /// <para>EMAIL</para>
        /// </summary>
        [NameInMap("channelType")]
        [Validation(Required=false)]
        public string ChannelType { get; set; }

        /// <summary>
        /// <para>The maximum number of notification targets to return. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The name used for fuzzy matching of notification targets. If both <c>name</c> and <c>address</c> are specified, the results must meet both filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Operations</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
