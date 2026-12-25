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
            /// <item><description><b>Incident</b>: security events.</description></item>
            /// <item><description><b>Suspicious</b>: security alerts.</description></item>
            /// <item><description><b>Hc</b>: baseline checks.</description></item>
            /// <item><description><b>Cspm</b>: Cloud Security Posture Management (CSPM).</description></item>
            /// <item><description><b>Agentless</b>: agentless detection.</description></item>
            /// <item><description><b>Filedetect</b>: malicious file SDK.</description></item>
            /// <item><description><b>Vul</b>: vulnerabilities.</description></item>
            /// <item><description><b>Rasp</b>: application protection.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Cspm</para>
            /// </summary>
            [NameInMap("Category")]
            [Validation(Required=false)]
            public string Category { get; set; }

            /// <summary>
            /// <para>The page number of the current page displayed during paging for a paged query.</para>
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
            /// <item><description><b>yundun_security_Weekreport</b>: vulnerability notifications.</description></item>
            /// <item><description><b>yundun_sas_antiransomware_task</b>: notifications for the execute results of the anti-ransomware node.</description></item>
            /// <item><description><b>sas_healthcheck</b>: baseline check notifications.</description></item>
            /// <item><description><b>sas_suspicious</b>: Threat Detection Service security alerting notifications.</description></item>
            /// <item><description><b>yundun_aegis_AV_true</b>: precise defense notifications.</description></item>
            /// <item><description><b>yundun_sas_ak_leakage</b>: AccessKey leak intelligence notifications.</description></item>
            /// <item><description><b>yundun_sas_config_alert</b>: cloud platform configuration check notifications.</description></item>
            /// <item><description><b>yundun_sas_vul_Emergency</b>: emergency vulnerability intelligence notifications.</description></item>
            /// <item><description><b>yundun_webguard_event</b>: web tamper-proofing notifications.</description></item>
            /// <item><description><b>yundun_sas_cloud_native_firewall</b>: container firewall anomaly alerting notifications.</description></item>
            /// <item><description><b>yundun_sas_cloud_native_firewall_Defense</b>: container firewall proactive defense notifications.</description></item>
            /// <item><description><b>yundun_IP_Blocking</b>: malicious IP blocking alerting notifications.</description></item>
            /// <item><description><b>yundun_sas_anti_virus_config</b>: virus scan notifications.</description></item>
            /// <item><description><b>yundun_sas_log</b>: log volume exceeded notifications.</description></item>
            /// <item><description><b>yundun_honeypot_alarm</b>: cloud honeypot alerting notifications.</description></item>
            /// <item><description><b>aliyun_rasp_alarm</b>: application security alerting notifications.</description></item>
            /// <item><description><b>virusScheduleTask</b>: notifications for the completion of scheduled virus defense scans.</description></item>
            /// <item><description><b>yundun_anti_Virus</b>: notifications for unperformed security scans.</description></item>
            /// <item><description><b>sas_vulnerability</b>: vulnerability notifications.</description></item>
            /// <item><description><b>weeklyreport</b>: weekly report notifications.</description></item>
            /// <item><description><b>agent</b>: client offline notifications.</description></item>
            /// <item><description><b>bruteforcesuccess</b>: brute-force attacks prevention notifications.</description></item>
            /// <item><description><b>webshell</b>: webshell notifications.</description></item>
            /// <item><description><b>suspicious</b>: Server Guard alerting notifications.</description></item>
            /// <item><description><b>patch</b>: deprecated and can be ignored.</description></item>
            /// <item><description><b>remotelogin</b>: remote logon notifications.</description></item>
            /// <item><description><b>health</b>: security check notifications.</description></item>
            /// <item><description><b>yundun_sas_cloudsiem_log</b>: CTDR log volume exceeded reminder notifications.<remarks>
            /// <para>The system will send <b>yundun_security_Weekreport</b> as a weekly report to notify you of unhandled vulnerabilities.</para>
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
            /// <item><description><b>1</b>: text message enabled.</description></item>
            /// <item><description><b>2</b>: email enabled.</description></item>
            /// <item><description><b>4</b>: internal message enabled.</description></item>
            /// <item><description><b>3</b>: text message and email enabled.</description></item>
            /// <item><description><b>5</b>: text message and internal message enabled.</description></item>
            /// <item><description><b>6</b>: email and internal message enabled.</description></item>
            /// <item><description><b>7</b>: text message, email, and internal message enabled.</description></item>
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
            /// <item><description><b>0</b>: no limit.</description></item>
            /// <item><description><b>1</b>: Notifications are sent between 08:00 and 22:00.</description></item>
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
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D185B7FF-E24C-422D-83D3-C2A25C7A2727</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
