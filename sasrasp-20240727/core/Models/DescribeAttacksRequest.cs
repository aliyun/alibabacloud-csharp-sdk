// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeAttacksRequest : TeaModel {
        /// <summary>
        /// <para>The type of the agent to retrieve. Only sas is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sas</para>
        /// </summary>
        [NameInMap("AgentType")]
        [Validation(Required=false)]
        public string AgentType { get; set; }

        /// <summary>
        /// <para>The application ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeSasApplications~~">DescribeSasApplications</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>67e283ee866f097cf07d****</para>
        /// </summary>
        [NameInMap("ApplicationId")]
        [Validation(Required=false)]
        public string ApplicationId { get; set; }

        /// <summary>
        /// <para>The ID of the attacked host.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127.0.0.1</para>
        /// </summary>
        [NameInMap("AttackHostId")]
        [Validation(Required=false)]
        public string AttackHostId { get; set; }

        /// <summary>
        /// <para>The attack type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>file_read: Arbitrary file read.</description></item>
        /// <item><description>sql: SQL injection.</description></item>
        /// <item><description>xxe: XML external entity (XXE) injection.</description></item>
        /// <item><description>ssrf: Malicious outbound connection.</description></item>
        /// <item><description>rce: Command execute.</description></item>
        /// <item><description>file: Malicious file read and write.</description></item>
        /// <item><description>thread_inject: Thread injection.</description></item>
        /// <item><description>file_upload: Malicious file upload.</description></item>
        /// <item><description>file_list: Folder traverse.</description></item>
        /// <item><description>memory_shell: In-memory webshell injection.</description></item>
        /// <item><description>jni: JNI injection.</description></item>
        /// <item><description>dns: Malicious DNS query.</description></item>
        /// <item><description>reflect: Malicious reflection invoke.</description></item>
        /// <item><description>file_delete: Arbitrary file deletion.</description></item>
        /// <item><description>jndi: JNDI injection.</description></item>
        /// <item><description>read_object: Deserialize sequence attack.</description></item>
        /// <item><description>dangerous_protocol: Dangerous protocol usage.</description></item>
        /// <item><description>attach: Malicious attach.</description></item>
        /// <item><description>expression: Expression injection.</description></item>
        /// <item><description>engine: DPI engine injection.</description></item>
        /// <item><description>beans: Malicious beans binding.</description></item>
        /// <item><description>classloader: Malicious class loading.</description></item>
        /// <item><description>jstl: JSTL arbitrary file inclusion.</description></item>
        /// <item><description>callable: Callback function execute.</description></item>
        /// <item><description>unserialize: Deserialize sequence.</description></item>
        /// <item><description>include: Malicious file inclusion.</description></item>
        /// <item><description>eval: Arbitrary code execute.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>sql</para>
        /// </summary>
        [NameInMap("AttackType")]
        [Validation(Required=false)]
        public string AttackType { get; set; }

        /// <summary>
        /// <para>The request URL.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://aliyun.com">http://aliyun.com</a></para>
        /// </summary>
        [NameInMap("AttackUrl")]
        [Validation(Required=false)]
        public string AttackUrl { get; set; }

        /// <summary>
        /// <para>The end time. The value is a UNIX timestamp in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1737216000000</para>
        /// </summary>
        [NameInMap("EndTimestamp")]
        [Validation(Required=false)]
        public long? EndTimestamp { get; set; }

        /// <summary>
        /// <para>The handling status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Unhandled.</description></item>
        /// <item><description>1: Handled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("HandleStatus")]
        [Validation(Required=false)]
        public int? HandleStatus { get; set; }

        /// <summary>
        /// <para>The handling method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>monitor: Monitor.</description></item>
        /// <item><description>block: Block.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>block</para>
        /// </summary>
        [NameInMap("HandlerType")]
        [Validation(Required=false)]
        public string HandlerType { get; set; }

        /// <summary>
        /// <para>The hostname.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lshm-sec-waf-new-38</para>
        /// </summary>
        [NameInMap("Hostname")]
        [Validation(Required=false)]
        public string Hostname { get; set; }

        /// <summary>
        /// <para>The IP address in the alert event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127.0.0.1</para>
        /// </summary>
        [NameInMap("Ip")]
        [Validation(Required=false)]
        public string Ip { get; set; }

        /// <summary>
        /// <para>The language type of the request and response messages. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The process ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10359</para>
        /// </summary>
        [NameInMap("Pid")]
        [Validation(Required=false)]
        public string Pid { get; set; }

        /// <summary>
        /// <para>The application language. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>java: Java.</description></item>
        /// <item><description>php: PHP.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>java</para>
        /// </summary>
        [NameInMap("RaspType")]
        [Validation(Required=false)]
        public string RaspType { get; set; }

        /// <summary>
        /// <para>The region. Only cn-hangzhou is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The IP address of the attacker.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127.0.0.1</para>
        /// </summary>
        [NameInMap("Remote")]
        [Validation(Required=false)]
        public string Remote { get; set; }

        /// <summary>
        /// <para>The severity level of the attack. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>low: Low.</description></item>
        /// <item><description>medium: Medium.</description></item>
        /// <item><description>high: High.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>high</para>
        /// </summary>
        [NameInMap("Severity")]
        [Validation(Required=false)]
        public string Severity { get; set; }

        /// <summary>
        /// <para>The start time. The value is a UNIX timestamp in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1727281449756</para>
        /// </summary>
        [NameInMap("StartTimestamp")]
        [Validation(Required=false)]
        public long? StartTimestamp { get; set; }

        /// <summary>
        /// <para>The unionId (employee ID) of the creator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2d14556b77cf1bf7c696e010aaa*****</para>
        /// </summary>
        [NameInMap("UnionId")]
        [Validation(Required=false)]
        public string UnionId { get; set; }

    }

}
