// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateOrUpdateDingTalkRequest : TeaModel {
        /// <summary>
        /// <para>The notification scope. The value is a JSON array that contains the following keys:</para>
        /// <list type="bullet">
        /// <item><description><b>type</b>: the type of the notification scope. Valid values:</description></item>
        /// <item><description><b>configItemList</b>: the list of check item notification configurations. The value is a JSON array that contains the following keys:<list type="bullet">
        /// <item><description><b>key</b>: the key of the check item notification configuration.</description></item>
        /// <item><description><b>valueList</b>: the values of the check item notification configuration. The value is a JSON array.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>For more information about the valid values, refer to the supplementary parameter descriptions.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;type&quot;:&quot;sas_analysis_online-sas-operation-log-sas-event-suspicious&quot;,&quot;configItemList&quot;:[{&quot;key&quot;:&quot;item_level&quot;,&quot;valueList&quot;:[&quot;all&quot;]},{&quot;key&quot;:&quot;event_type&quot;,&quot;valueList&quot;:[&quot;all&quot;]}]}]</para>
        /// </summary>
        [NameInMap("ConfigList")]
        [Validation(Required=false)]
        public string ConfigList { get; set; }

        /// <summary>
        /// <para>The language of the notification.</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("DingTalkLang")]
        [Validation(Required=false)]
        public string DingTalkLang { get; set; }

        /// <summary>
        /// <para>The IDs of the asset groups for threat detection notifications. The value is a JSON array.</para>
        /// <remarks>
        /// <para>The value is a JSON array. You can call the <a href="~~DescribeGroupStruct~~">DescribeGroupStruct</a> operation to query the IDs of the asset groups.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;10417151&quot;]</para>
        /// </summary>
        [NameInMap("GroupIdList")]
        [Validation(Required=false)]
        public string GroupIdList { get; set; }

        /// <summary>
        /// <para>Specifies the ID of the notification chatbot to modify.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeDingTalk~~">DescribeDingTalk</a> operation to query the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1589</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The notification frequency, in seconds.</para>
        /// <remarks>
        /// <para>A value of <b>0</b> indicates that the notification frequency is not limited.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("IntervalTime")]
        [Validation(Required=false)]
        public long? IntervalTime { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to query the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The name of the chatbot.</para>
        /// <remarks>
        /// <para>The DingTalk notification name must be 2 to 64 characters in length.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testNotify</para>
        /// </summary>
        [NameInMap("RuleActionName")]
        [Validation(Required=false)]
        public string RuleActionName { get; set; }

        /// <summary>
        /// <para>The webhook URL.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://oapi.dingtalk.com/robot/send?access_token=XXX">https://oapi.dingtalk.com/robot/send?access_token=XXX</a></para>
        /// </summary>
        [NameInMap("SendUrl")]
        [Validation(Required=false)]
        public string SendUrl { get; set; }

    }

}
