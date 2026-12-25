// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeNoticeConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of notification configurations.</para>
        /// </summary>
        [NameInMap("NoticeConfigList")]
        [Validation(Required=false)]
        public List<DescribeNoticeConfigResponseBodyNoticeConfigList> NoticeConfigList { get; set; }
        public class DescribeNoticeConfigResponseBodyNoticeConfigList : TeaModel {
            /// <summary>
            /// <para>The UID of the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12123414****</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The business category under the CloudMonitor notification configuration. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Incident</b>: Security event.</description></item>
            /// <item><description><b>Suspicious</b>: Security alert.</description></item>
            /// <item><description><b>Hc</b>: Baseline check.</description></item>
            /// <item><description><b>Cspm</b>: Cloud Security Posture Management (CSPM).</description></item>
            /// <item><description><b>Agentless</b>: Agentless detection.</description></item>
            /// <item><description><b>Filedetect</b>: Malicious file SDK.</description></item>
            /// <item><description><b>Vul</b>: Vulnerability.</description></item>
            /// <item><description><b>Rasp</b>: Application protection.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Cspm</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public string Category { get; set; }

            /// <summary>
            /// <para>The page number of the current page returned during paging for a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The project identity. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>yundun_security_Weekreport</b>: Vulnerability notification.</description></item>
            /// <item><description><b>yundun_sas_antiransomware_tas</b>k: Anti-ransomware node execute result notification.</description></item>
            /// <item><description><b>sas_healthcheck</b>: Baseline check notification.</description></item>
            /// <item><description><b>sas_suspicious</b>: Threat Detection Service security alerting notification.</description></item>
            /// <item><description><b>yundun_aegis_AV_true</b>: Precise defense notification.</description></item>
            /// <item><description><b>yundun_sas_ak_leakage</b>: AccessKey leak intelligence notification.</description></item>
            /// <item><description><b>yundun_sas_config_alert</b>: Cloud platform configuration check notification.</description></item>
            /// <item><description><b>yundun_sas_vul_Emergency</b>: Emergency vulnerability intelligence notification.</description></item>
            /// <item><description><b>yundun_webguard_event</b>: Web tamper-proofing notification.</description></item>
            /// <item><description><b>yundun_sas_cloud_native_firewall</b>: Container firewall anomaly alerting notification.</description></item>
            /// <item><description><b>yundun_sas_cloud_native_firewall_Defense</b>: Container firewall proactive defense notification.</description></item>
            /// <item><description><b>yundun_IP_Blocking</b>: Malicious IP blocking alerting notification.</description></item>
            /// <item><description><b>yundun_sas_anti_virus_config</b>: Virus scan notification.</description></item>
            /// <item><description><b>yundun_sas_log</b>: Log volume exceeded notification.</description></item>
            /// <item><description><b>yundun_honeypot_alarm</b>: Cloud honeypot alerting notification.</description></item>
            /// <item><description><b>aliyun_rasp_alarm</b>: Application security alerting notification.</description></item>
            /// <item><description><b>virusScheduleTask</b>: Scheduled virus scan completion notification.</description></item>
            /// <item><description><b>yundun_anti_Virus</b>: Security scan not performed notification.</description></item>
            /// <item><description><b>sas_vulnerability</b>: Vulnerability notification.</description></item>
            /// <item><description><b>weeklyreport</b>: Weekly report notification.</description></item>
            /// <item><description><b>agent</b>: Client offline notification.</description></item>
            /// <item><description><b>bruteforcesuccess</b>: Anti-brute-force attacks notification.</description></item>
            /// <item><description><b>webshell</b>: Webshell notification.</description></item>
            /// <item><description><b>suspicious</b>: Server Guard alerting notification.</description></item>
            /// <item><description><b>patch</b>: Deprecated. Ignore this value.</description></item>
            /// <item><description><b>remotelogin</b>: Remote logon notification.</description></item>
            /// <item><description><b>health</b>: Security check notification.</description></item>
            /// <item><description><b>yundun_sas_cloudsiem_log</b>: Threat analysis log volume exceeded reminder notification.<remarks>
            /// <para><b>yundun_security_Weekreport</b> sends a weekly report to notify you of unhandled vulnerabilities.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>sas_suspicious</para>
            /// </summary>
            [NameInMap("Project")]
            [Validation(Required=false)]
            public string Project { get; set; }

            /// <summary>
            /// <para>The notification method. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: SMS enabled.</description></item>
            /// <item><description><b>2</b>: Email enabled.</description></item>
            /// <item><description><b>4</b>: Internal message enabled.</description></item>
            /// <item><description><b>3</b>: SMS and email enabled.</description></item>
            /// <item><description><b>5</b>: SMS and internal message enabled.</description></item>
            /// <item><description><b>6</b>: Email and internal message enabled.</description></item>
            /// <item><description><b>7</b>: SMS, email, and internal message enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("Route")]
            [Validation(Required=false)]
            public int? Route { get; set; }

            /// <summary>
            /// <para>The time limit for notifications. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: No limit.</description></item>
            /// <item><description><b>1</b>: Send notifications between 08:00 and 22:00.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TimeLimit")]
            [Validation(Required=false)]
            public int? TimeLimit { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. This ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D185B7FF-E24C-422D-83D3-C2A25C7A2727</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
