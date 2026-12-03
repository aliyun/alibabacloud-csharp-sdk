// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class OperateUnknownThreatDetectMachineRequest : TeaModel {
        /// <summary>
        /// <para>The operation type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>restart_study</b>: Restarts learning.</description></item>
        /// <item><description><b>increment_study</b>: Performs incremental learning.</description></item>
        /// <item><description><b>change_status</b>: Modifies the status.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>restart_study</para>
        /// </summary>
        [NameInMap("OperateType")]
        [Validation(Required=false)]
        public string OperateType { get; set; }

        /// <summary>
        /// <para>The target status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>monitoring</b>: Alerting.</description></item>
        /// <item><description><b>blocking</b>: Blocking.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>monitoring</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The list of server UUIDs.</para>
        /// </summary>
        [NameInMap("UuidList")]
        [Validation(Required=false)]
        public List<string> UuidList { get; set; }

    }

}
