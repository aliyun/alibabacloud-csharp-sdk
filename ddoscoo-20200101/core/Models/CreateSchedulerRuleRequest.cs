// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class CreateSchedulerRuleRequest : TeaModel {
        /// <summary>
        /// <para>The details of the CDN interaction rule. The value is a character string in JSON format. The structure is as follows:</para>
        /// <list type="bullet">
        /// <item><description><b>ParamType</b>: the type of CDN interaction. This parameter is required and must be a character string. Valid values:<list type="bullet">
        /// <item><description><b>cdn</b>: CDN interaction </description></item>
        /// <item><description><b>dcdn</b>: DCDN interaction</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>ParamData</b>: the parameters for CDN interaction. This parameter is required and must be a map. The structure is as follows:<list type="bullet">
        /// <item><description><b>Domain</b>: the accelerated domain name in CDN. This parameter is required and must be a character string.</description></item>
        /// <item><description><b>Cname</b>: the CNAME of the accelerated domain name. This parameter is required and must be a character string.</description></item>
        /// <item><description><b>AccessQps</b>: the threshold for access QPS. This parameter is required and must be an integer. If the QPS exceeds the threshold, traffic is switched to Anti-DDoS Pro and Anti-DDoS Premium.</description></item>
        /// <item><description><b>UpstreamQps</b>: the threshold for back-to-origin QPS. This parameter is optional and must be an integer. If the QPS is lower than the threshold, traffic is switched to CDN.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ParamType&quot;:&quot;cdn&quot;,&quot;ParamData&quot;:{&quot;Domain&quot;:&quot;example.aliyundoc.com&quot;,&quot;Cname&quot;:&quot;demo.aliyundoc.com&quot;,&quot;AccessQps&quot;:100,&quot;UpstreamQps&quot;:100}}</para>
        /// </summary>
        [NameInMap("Param")]
        [Validation(Required=false)]
        public string Param { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the Anti-DDoS Pro or Anti-DDoS Premium instance belongs in Resource Management. By default, this parameter is empty, which indicates that the instance belongs to the default resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The name of the rule.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testrule</para>
        /// </summary>
        [NameInMap("RuleName")]
        [Validation(Required=false)]
        public string RuleName { get; set; }

        /// <summary>
        /// <para>The type of the rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>2</b>: tiered protection</description></item>
        /// <item><description><b>3</b>: cross-border acceleration</description></item>
        /// <item><description><b>5</b>: CDN or DCDN interaction</description></item>
        /// <item><description><b>6</b>: cloud service interaction</description></item>
        /// <item><description><b>8</b>: secure acceleration</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("RuleType")]
        [Validation(Required=false)]
        public int? RuleType { get; set; }

        /// <summary>
        /// <para>The details of the general interaction rule. The value is a character string in JSON format. The structure is as follows:</para>
        /// <list type="bullet">
        /// <item><description><b>Type</b>: the address format of the resource for interaction. This parameter is required and must be a character string. Valid values:<list type="bullet">
        /// <item><description><b>A</b>: IP address</description></item>
        /// <item><description><b>CNAME</b>: domain name</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Value</b>: the address of the resource for interaction. This parameter is required and must be a character string.</description></item>
        /// <item><description><b>Priority</b>: the priority of the rule. This parameter is required and must be an integer. Valid values: <b>0</b> to <b>100</b>. A larger value indicates a higher priority.</description></item>
        /// <item><description><b>ValueType</b>: the type of the resource for interaction. This parameter is required and must be an integer. Valid values:<list type="bullet">
        /// <item><description><b>1</b>: IP address of Anti-DDoS Pro and Anti-DDoS Premium</description></item>
        /// <item><description><b>2</b>: IP addresses of cloud resources (tiered protection)</description></item>
        /// <item><description><b>3</b>: IP address of an acceleration line (cross-border acceleration)</description></item>
        /// <item><description><b>5</b>: accelerated domain name (CDN interaction)</description></item>
        /// <item><description><b>6</b>: IP addresses of cloud resources (cloud service interaction)</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>RegionId</b>: the region ID. This parameter is optional and must be a character string. It is required when <b>ValueType</b> is set to <b>2</b>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Type&quot;:&quot;A&quot;, &quot;Value&quot;:&quot;1.1.XX.XX&quot;, &quot;Priority&quot;:80,&quot;ValueType&quot;:2, &quot;RegionId&quot;:&quot;cn-hangzhou&quot; },{&quot;Type&quot;:&quot;A&quot;, &quot;Value&quot;:&quot;203.199.XX.XX&quot;, &quot;Priority&quot;:80,&quot;ValueType&quot;:1}]</para>
        /// </summary>
        [NameInMap("Rules")]
        [Validation(Required=false)]
        public string Rules { get; set; }

    }

}
