// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class ModifyIntelligentAuditRequest : TeaModel {
        /// <summary>
        /// <para>The number of days to retain SQL asset details. If this parameter is omitted, the existing configuration is retained. Default value for the first time: 7.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("AuditRetentionDays")]
        [Validation(Required=false)]
        public int? AuditRetentionDays { get; set; }

        /// <summary>
        /// <para>The SQL asset switch. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>enable</b>: Enables the SQL asset.</description></item>
        /// <item><description><b>disable</b>: Disables the SQL asset.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enable</para>
        /// </summary>
        [NameInMap("AuditSwitch")]
        [Validation(Required=false)]
        public string AuditSwitch { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-uf6wjk5xxxxxxx</para>
        /// </summary>
        [NameInMap("DBInstanceName")]
        [Validation(Required=false)]
        public string DBInstanceName { get; set; }

        /// <summary>
        /// <para>Specifies whether to retain the legacy SLS SQL asset delivery. If this parameter is omitted, the existing configuration is retained. Default value for the first time: <b>true</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Retains the legacy SLS SQL asset delivery.</description></item>
        /// <item><description><b>false</b>: Does not retain the legacy SLS SQL asset delivery.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("KeepOldAudit")]
        [Validation(Required=false)]
        public bool? KeepOldAudit { get; set; }

        /// <summary>
        /// <para>The region ID. You can call the DescribeRegions operation to query the region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
