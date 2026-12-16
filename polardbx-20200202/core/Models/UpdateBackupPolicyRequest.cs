// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardbx20200202.Models
{
    public class UpdateBackupPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The backup cycle. You must specify at least two days. The value is a 7-digit number. Each digit from left to right indicates whether backup is enabled from Monday to Sunday. A value of 0 indicates that backup is disabled, and a value of 1 indicates that backup is enabled:</para>
        /// <list type="bullet">
        /// <item><description>First digit: Monday</description></item>
        /// <item><description>Second digit: Tuesday</description></item>
        /// <item><description>Third digit: Wednesday</description></item>
        /// <item><description>Fourth digit: Thursday</description></item>
        /// <item><description>Fifth digit: Friday</description></item>
        /// <item><description>Sixth digit: Saturday</description></item>
        /// <item><description>Seventh digit: Sunday</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1001000</para>
        /// </summary>
        [NameInMap("BackupPeriod")]
        [Validation(Required=false)]
        public string BackupPeriod { get; set; }

        /// <summary>
        /// <para>The daily backup start time in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>03:00Z</para>
        /// </summary>
        [NameInMap("BackupPlanBegin")]
        [Validation(Required=false)]
        public string BackupPlanBegin { get; set; }

        /// <summary>
        /// <para>The retention period of backup sets, in days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("BackupSetRetention")]
        [Validation(Required=false)]
        public int? BackupSetRetention { get; set; }

        /// <summary>
        /// <para>The backup type. Only 0 is supported, which indicates quick backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("BackupType")]
        [Validation(Required=false)]
        public string BackupType { get; set; }

        /// <summary>
        /// <para>The backup method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>P</b>: physical backup</description></item>
        /// <item><description><b>L</b>: logical backup</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>P</para>
        /// </summary>
        [NameInMap("BackupWay")]
        [Validation(Required=false)]
        public string BackupWay { get; set; }

        /// <summary>
        /// <para>The interval for cold data backups, in days. Valid values: 1 to 59.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("ColdDataBackupInterval")]
        [Validation(Required=false)]
        public int? ColdDataBackupInterval { get; set; }

        /// <summary>
        /// <para>The retention period of cold data backups, in days. Valid values: 30 to 730.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("ColdDataBackupRetention")]
        [Validation(Required=false)]
        public int? ColdDataBackupRetention { get; set; }

        /// <summary>
        /// <para>The retention period of cross-region data backups, in days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("CrossRegionDataBackupRetention")]
        [Validation(Required=false)]
        public int? CrossRegionDataBackupRetention { get; set; }

        /// <summary>
        /// <para>The number of days selected for cross-region backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3,7,1,5,6,2,4</para>
        /// </summary>
        [NameInMap("CrossRegionFilterValue")]
        [Validation(Required=false)]
        public string CrossRegionFilterValue { get; set; }

        /// <summary>
        /// <para>The retention period of cross-region log backups, in days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("CrossRegionLogBackupRetention")]
        [Validation(Required=false)]
        public int? CrossRegionLogBackupRetention { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pxc-hzjasdyuoo</para>
        /// </summary>
        [NameInMap("DBInstanceName")]
        [Validation(Required=false)]
        public string DBInstanceName { get; set; }

        /// <summary>
        /// <para>The destination region for cross-region backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("DestCrossRegion")]
        [Validation(Required=false)]
        public string DestCrossRegion { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable immutable backup. Set the value to true to enable this feature. After it is enabled, it cannot be disabled. If it is already enabled, you cannot set the value to false. If you do not specify this parameter, the current state is maintained. After this feature is enabled, you cannot cancel the original backup days or shorten the backup retention period.</para>
        /// </summary>
        [NameInMap("EnableImmutableBackup")]
        [Validation(Required=false)]
        public bool? EnableImmutableBackup { get; set; }

        /// <summary>
        /// <para>Specifies whether to forcibly clear binary logs when the total space usage of the instance exceeds 80% or the remaining space is less than 50 GB. The system clears the earliest binary logs until the total space usage drops below 80% and the remaining space is greater than 50 GB. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: yes</description></item>
        /// <item><description><b>0</b>: no</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ForceCleanOnHighSpaceUsage")]
        [Validation(Required=false)]
        public int? ForceCleanOnHighSpaceUsage { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable cross-region data backup. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsCrossRegionDataBackupEnabled")]
        [Validation(Required=false)]
        public bool? IsCrossRegionDataBackupEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable cross-region log backup. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsCrossRegionLogBackupEnabled")]
        [Validation(Required=false)]
        public bool? IsCrossRegionLogBackupEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable backup. The value is fixed to 1, which indicates that backup is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("IsEnabled")]
        [Validation(Required=false)]
        public int? IsEnabled { get; set; }

        /// <summary>
        /// <para>The local retention period of log backups, in hours. Valid values: 0 to 168 (7 × 24). A value of 0 indicates that log backups are not retained. Default value: 7.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("LocalLogRetention")]
        [Validation(Required=false)]
        public int? LocalLogRetention { get; set; }

        /// <summary>
        /// <para>The number of local binary logs to retain. Valid values: 6 to 100. Default value: 60.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("LocalLogRetentionNumber")]
        [Validation(Required=false)]
        public int? LocalLogRetentionNumber { get; set; }

        /// <summary>
        /// <para>The maximum space usage of local binary logs. The parameter size is 0 to 50. This is a loop space. Default value: 30.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("LogLocalRetentionSpace")]
        [Validation(Required=false)]
        public int? LogLocalRetentionSpace { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The remote retention period of log backups, in days. Valid values: 7 to 730. Default value: 7.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("RemoveLogRetention")]
        [Validation(Required=false)]
        public int? RemoveLogRetention { get; set; }

    }

}
