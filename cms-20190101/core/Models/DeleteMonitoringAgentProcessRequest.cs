// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DeleteMonitoringAgentProcessRequest : TeaModel {
        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-KpVny6l****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The process ID.</para>
        /// <remarks>
        /// <para>You must specify either <c>ProcessId</c> or <c>ProcessName</c>. Obtain the ProcessId from the returned records of DescribeMonitoringAgentProcesses for the target InstanceId. Do not guess based on the operating system process name or records from other hosts.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123****</para>
        /// </summary>
        [NameInMap("ProcessId")]
        [Validation(Required=false)]
        public string ProcessId { get; set; }

        /// <summary>
        /// <para>The process name.</para>
        /// <remarks>
        /// <para>You must specify either <c>ProcessId</c> or <c>ProcessName</c>. Obtain the ProcessName from the returned records of DescribeMonitoringAgentProcesses for the target InstanceId. Do not guess based on the operating system process name or records from other hosts.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>http</para>
        /// </summary>
        [NameInMap("ProcessName")]
        [Validation(Required=false)]
        public string ProcessName { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
