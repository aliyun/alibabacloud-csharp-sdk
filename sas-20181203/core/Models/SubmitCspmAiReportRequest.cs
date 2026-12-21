// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class SubmitCspmAiReportRequest : TeaModel {
        /// <summary>
        /// <para>The scope of check items. The value is a JSON array string. Each element contains the following fields: type (the level-1 category of the check item standard, which is the Type value returned by ListCheckStandard, such as AISPM, IDENTITY_PERMISSION, RISK, and COMPLIANCE) and standardIds (an array of level-2 category standard IDs, which are the Id values returned by ListCheckStandard). This parameter is required and must be a non-empty JSON array. Otherwise, the system returns InvalidParam.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;type&quot;:&quot;AISPM&quot;,&quot;standardIds&quot;:[1,2]},{&quot;type&quot;:&quot;COMPLIANCE&quot;,&quot;standardIds&quot;:[4,39]}]</para>
        /// </summary>
        [NameInMap("CheckScope")]
        [Validation(Required=false)]
        public string CheckScope { get; set; }

        /// <summary>
        /// <para>The end time of the statistical scope for the report data. The value is a UNIX timestamp in milliseconds. This parameter is required and must be later than the value of StartTime. Otherwise, the system returns InvalidParam.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1779178400000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The reserved parameter. The server in the current version does not consume this parameter. Specifying this parameter does not take effect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-idempotent-key</para>
        /// </summary>
        [NameInMap("IdempotentKey")]
        [Validation(Required=false)]
        public string IdempotentKey { get; set; }

        /// <summary>
        /// <para>The rendering language of the report. The value is stored in the filter snapshot and passed to the rendering service during the PDF rendering phase. Default value: <b>zh</b>. Valid values:</para>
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
        /// <para>The report generation mode. Currently, only <b>HISTORY_DATA</b> (generates a report based on historical check data) is supported. If you specify other values, the system returns InvalidParam. This parameter is required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HISTORY_DATA</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The name of the report. This parameter is optional. If you do not specify this parameter or leave it empty, the server automatically generates a name in the cspm_report_&lt;13-digit millisecond timestamp&gt; format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CSPM AI intelligent report</para>
        /// </summary>
        [NameInMap("ReportName")]
        [Validation(Required=false)]
        public string ReportName { get; set; }

        /// <summary>
        /// <para>The start time of the statistical scope for the report data. The value is a UNIX timestamp in milliseconds. This parameter is required and must be earlier than the value of EndTime. Otherwise, the system returns InvalidParam. This parameter is used to filter historical check data within the specified time range.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1778573600000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The reserved parameter. The server in the current version does not consume this parameter. Specifying this parameter does not take effect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-task-id</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The list of cloud vendors covered by the report. This parameter is required and cannot be an empty list. Otherwise, the system returns InvalidParam. Representative valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ALIYUN</b>: Alibaba Cloud</description></item>
        /// <item><description><b>TENCENT</b>: Tencent Cloud</description></item>
        /// <item><description><b>HUAWEICLOUD</b>: Huawei Cloud</description></item>
        /// <item><description><b>MICROSOFT</b>: Azure</description></item>
        /// <item><description><b>AWS</b>: Amazon Web Services (AWS)
        /// The backend does not perform closed enumeration validation on the values. Other vendor identifiers are subject to the actual support of the server.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Vendors")]
        [Validation(Required=false)]
        public List<string> Vendors { get; set; }

    }

}
