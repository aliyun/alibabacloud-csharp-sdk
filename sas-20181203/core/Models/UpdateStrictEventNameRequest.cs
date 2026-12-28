// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateStrictEventNameRequest : TeaModel {
        /// <summary>
        /// <para>The list of strict mode alerts to be modified. This is a full list. Strict mode alerts not included in the list will be subjected to the opposite operation.</para>
        /// <remarks>
        /// <h2>You can call the <a href="~~DescribeStrictEventName~~">DescribeStrictEventName</a> operation to obtain the list of all strict mode alerts.</h2>
        /// </remarks>
        /// </summary>
        [NameInMap("EventNameList")]
        [Validation(Required=false)]
        public List<string> EventNameList { get; set; }

        /// <summary>
        /// <para>Specifies the language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The action operator for the rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><em>on</em>: enables alerts.</description></item>
        /// <item><description><em>off</em>: disables alerts.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>on</para>
        /// </summary>
        [NameInMap("Operator")]
        [Validation(Required=false)]
        public string Operator { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The ID is an Alibaba Cloud account ID.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1766185894104675</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
