// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class ConfigWebCCRuleV2Request : TeaModel {
        /// <summary>
        /// <para>The domain name of the website service.</para>
        /// <remarks>
        /// <para>The domain name must have a traffic forwarding rule configured for website services. You can call <a href="https://help.aliyun.com/document_detail/91724.html">DescribeDomains</a> to query all domain names.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The validity period of the rule. Unit: seconds. Default value: 0, which indicates that the rule permanently takes effect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Expires")]
        [Validation(Required=false)]
        public long? Expires { get; set; }

        /// <summary>
        /// <para>The configuration of the frequency control rule, expressed as a JSON-formatted string. The structure is as follows:</para>
        /// <list type="bullet">
        /// <item><description><para><b>action</b>: String type, required. The action to perform when a match occurs. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>block</b>: Blocks the request.</description></item>
        /// <item><description><b>challenge</b>: JavaScript Challenge.</description></item>
        /// <item><description><b>watch</b>: Monitors the request.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><b>name</b>: String type, required. The name of the rule.</para>
        /// </description></item>
        /// <item><description><para><b>condition</b>: Map type, required. The match conditions. The structure is as follows:</para>
        /// <remarks>
        /// <para>If multiple match conditions are specified, they are evaluated using the AND logical operator.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><para><b>field</b>: String type, required. The match field.</para>
        /// </description></item>
        /// <item><description><para><b>match_method</b>: String type, required. The match method.</para>
        /// <remarks>
        /// <para>For more information about the valid values of <b>field</b> and <b>match_method</b>, see the supplementary description below the request parameter table.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para><b>header_name</b>: String type, optional. The name of the custom HTTP header field.</para>
        /// <remarks>
        /// <para>This parameter is valid only when <b>field</b> is set to <b>header</b>.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para><b>content</b>: String type, required. The match content.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><b>ratelimit</b>: String type, required. The rate limiting field. You can collect frequency statistics based on IP addresses or custom headers. The structure is as follows:</para>
        /// <list type="bullet">
        /// <item><description><b>interval</b>: Integer type, required. The statistical period. Unit: seconds.</description></item>
        /// <item><description><b>ttl</b>: Integer type, required. The duration of the action. Unit: seconds.</description></item>
        /// <item><description><b>threshold</b>: Integer type, required. The threshold.</description></item>
        /// <item><description><b>subkey</b>: String type, optional. The name of the field. This parameter is required only when the statistical source is a header.</description></item>
        /// <item><description><b>target</b>: String type, required. The statistical source. Valid values: <b>ip</b> and <b>header</b>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><b>status_code</b>: String type, optional. Enabling status code field. You can collect statistics based on the number or frequency of status codes. The structure is as follows:</para>
        /// <list type="bullet">
        /// <item><description><b>enabled</b>: Boolean type, required. Specifies whether to enable status code statistics.</description></item>
        /// <item><description><b>code</b>: Integer type, required. Enabling status code. Valid values: <b>100</b> to <b>599</b>.</description></item>
        /// <item><description><b>use_ratio</b>: Boolean type, required. Specifies whether to use a ratio.</description></item>
        /// <item><description><b>ratio_threshold</b>: Integer type, optional. The ratio of enabling status code. When a ratio is used, the action is triggered only when the ratio of the corresponding status code reaches the <b>ratio_threshold</b>. Valid values: <b>1</b> to <b>100</b>.</description></item>
        /// <item><description><b>count_threshold</b>: Integer type, optional. The number of times enabling status code appears. When a ratio is not used, the action is triggered only when the number of times the corresponding status code appears reaches the <b>count_threshold</b>. Valid values: <b>2</b> to <b>50000</b>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><b>statistics</b>: String type, optional. The deduplication statistics. This parameter can be left empty. If it is left empty, deduplication is not performed. The structure is as follows:</para>
        /// <list type="bullet">
        /// <item><description><b>mode</b>: String type, required. Specifies whether to enable deduplication for statistics. Valid values:<list type="bullet">
        /// <item><description><b>count</b>: no deduplication</description></item>
        /// <item><description><b>distinct</b>: deduplication</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>field</b>: String type, required. The statistical source for deduplication. Valid values: <b>ip</b>, <b>header</b>, and <b>uri</b>.</description></item>
        /// <item><description><b>header_name</b>: String type, optional. The name of the field. This parameter is required only when the statistical source is <b>header</b>.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;action&quot;:&quot;block&quot;,&quot;name&quot;:&quot;trdsss&quot;,&quot;statistics&quot;:{&quot;mode&quot;:&quot;count&quot;,&quot;field&quot;:&quot;header&quot;,&quot;header_name&quot;:&quot;hahah&quot;},&quot;ratelimit&quot;:{&quot;interval&quot;:60,&quot;ttl&quot;:300,&quot;threshold&quot;:70,&quot;target&quot;:&quot;ip&quot;},&quot;status_code&quot;:{&quot;enabled&quot;:true,&quot;code&quot;:404,&quot;use_ratio&quot;:true,&quot;ratio_threshold&quot;:80,&quot;count_threshold&quot;:2},&quot;condition&quot;:[{&quot;field&quot;:&quot;ip&quot;,&quot;match_method&quot;:&quot;belong&quot;,&quot;content&quot;:&quot;1.1.1.1&quot;}]}]</para>
        /// </summary>
        [NameInMap("RuleList")]
        [Validation(Required=false)]
        public string RuleList { get; set; }

    }

}
