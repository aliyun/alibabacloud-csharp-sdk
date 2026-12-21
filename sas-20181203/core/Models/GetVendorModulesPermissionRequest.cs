// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetVendorModulesPermissionRequest : TeaModel {
        /// <summary>
        /// <para>The cloud provider identifier. Required. The value is validated against the provider enumeration in a case-insensitive manner. If the value is invalid, the error code -101 (InvalidParameter) is returned. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ALIYUN</b>: Alibaba Cloud</description></item>
        /// <item><description><b>OUT</b>: Off-cloud</description></item>
        /// <item><description><b>IDC</b>: IDC</description></item>
        /// <item><description><b>Tencent</b>: Tencent Cloud</description></item>
        /// <item><description><b>HUAWEICLOUD</b>: Huawei Cloud</description></item>
        /// <item><description><b>Azure</b>: Microsoft Azure</description></item>
        /// <item><description><b>IMPORT</b>: Import</description></item>
        /// <item><description><b>AWS</b>: AWS</description></item>
        /// <item><description><b>TRIPARTITE</b>: Third-party</description></item>
        /// <item><description><b>SAE</b>: SAE</description></item>
        /// <item><description><b>PAI</b>: PAI</description></item>
        /// <item><description><b>FLINK</b>: FLINK</description></item>
        /// <item><description><b>CHAITIN</b>: Chaitin Technology</description></item>
        /// <item><description><b>FORTINET</b>: Fortinet</description></item>
        /// <item><description><b>THREATBOOK</b>: ThreatBook</description></item>
        /// <item><description><b>APACHE</b>: APACHE</description></item>
        /// <item><description><b>AWS_S3</b>: AWS_S3</description></item>
        /// <item><description><b>SALESFORCE</b>: SALESFORCE</description></item>
        /// <item><description><b>LARK</b>: LARK</description></item>
        /// <item><description><b>AKAMAI</b>: AKAMAI</description></item>
        /// <item><description><b>SERVICENOW</b>: SERVICENOW</description></item>
        /// <item><description><b>ATLASSIAN</b>: ATLASSIAN</description></item>
        /// <item><description><b>AZURE_BLOB</b>: AZURE_BLOB</description></item>
        /// <item><description><b>WIZ</b>: Wiz</description></item>
        /// <item><description><b>CROWDSTRIKE</b>: CROWDSTRIKE</description></item>
        /// <item><description><b>OPENCTI</b>: OPENCTI</description></item>
        /// <item><description><b>ECD</b>: WUYING Workspace</description></item>
        /// <item><description><b>WUYING_WORKSTATION_JVS_CLAW</b>: WUYING Workstation</description></item>
        /// <item><description><b>BM_LINGJUN</b>: Lingjun</description></item>
        /// <item><description><b>SASE_EDR</b>: SASE_EDR</description></item>
        /// <item><description><b>ACS</b>: ACS</description></item>
        /// <item><description><b>VOLCENGINE</b>: Volcengine</description></item>
        /// <item><description><b>RDS_CUSTOM</b>: Semi-managed RDS</description></item>
        /// <item><description><b>google</b>: Google Cloud</description></item>
        /// <item><description><b>StateCloud</b>: e-Surfing Cloud</description></item>
        /// <item><description><b>BaiduCloud</b>: Baidu AI Cloud</description></item>
        /// <item><description><b>UCloud</b>: UCloud</description></item>
        /// <item><description><b>KingsoftCloud</b>: Kingsoft Cloud</description></item>
        /// <item><description><b>OracleCloud</b>: Oracle Cloud</description></item>
        /// <item><description><b>ALIYUN_ENS</b>: Alibaba Cloud ENS</description></item>
        /// <item><description><b>Dify</b>: Dify</description></item>
        /// <item><description><b>Bailian</b>: Bailian</description></item>
        /// <item><description><b>PAIAgent</b>: PAIAgent</description></item>
        /// <item><description><b>VolcanoCloud</b>: VolcanoCloud</description></item>
        /// <item><description><b>OpenClaw</b>: OpenClaw</description></item>
        /// <item><description><b>AgentRun</b>: AgentRun
        /// Permission data is returned only for providers configured in the server-side permission configuration for multi-cloud authorization scenarios. For other valid values, the Data parameter is empty.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>google</para>
        /// </summary>
        [NameInMap("Vendor")]
        [Validation(Required=false)]
        public string Vendor { get; set; }

    }

}
