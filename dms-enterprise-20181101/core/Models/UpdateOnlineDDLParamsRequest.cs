// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class UpdateOnlineDDLParamsRequest : TeaModel {
        /// <summary>
        /// <para>The cleanup strategy for the original table after table cutover is completed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>DROP: Automatically deletes the invalidated original table.</description></item>
        /// <item><description>MOVE: Moves the invalidated original table to the test database for manual cleanup.</description></item>
        /// <item><description>NOTHING: Retains the invalidated original table in the original database for manual cleanup.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DROP</para>
        /// </summary>
        [NameInMap("CleanStrategy")]
        [Validation(Required=false)]
        public string CleanStrategy { get; set; }

        /// <summary>
        /// <para>The full copy strategy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>AUTO: DMS dynamically adjusts the single copy size based on database performance. Do not specify CopyChunkSize at the same time.</description></item>
        /// <item><description>RUNNING: Copies data at a specified fixed size. You must specify CopyChunkSize at the same time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>RUNNING</para>
        /// </summary>
        [NameInMap("CopyChunkMode")]
        [Validation(Required=false)]
        public string CopyChunkMode { get; set; }

        /// <summary>
        /// <para>The number of rows for a single full copy. Pass this parameter as a string of an integer. Valid values: 1 to 60000. Set this parameter only when CopyChunkMode is set to RUNNING, and you must specify this parameter together with CopyChunkMode. A larger number of rows per copy usually shortens the full copy time but has a greater impact on your business.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("CopyChunkSize")]
        [Validation(Required=false)]
        public string CopyChunkSize { get; set; }

        /// <summary>
        /// <para>The number of retries when table cutover fails. Pass this parameter as a string of an integer. Valid values: 1 to 30.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("CutoverFailRetryTimes")]
        [Validation(Required=false)]
        public string CutoverFailRetryTimes { get; set; }

        /// <summary>
        /// <para>The lock timeout period during table cutover, in seconds. Pass this parameter as a string of an integer. Valid values: 1 to 30.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("CutoverLockTimeSeconds")]
        [Validation(Required=false)]
        public string CutoverLockTimeSeconds { get; set; }

        /// <summary>
        /// <para>The end time of the table cutover time window, in the HH:mm:ss format. You must specify this parameter together with CutoverWindowStartTime. The end time must be later than the start time by at least 30 minutes. Cross-day windows are not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13:00:00</para>
        /// </summary>
        [NameInMap("CutoverWindowEndTime")]
        [Validation(Required=false)]
        public string CutoverWindowEndTime { get; set; }

        /// <summary>
        /// <para>The start time of the table cutover time window, in the HH:mm:ss format. You must specify this parameter together with CutoverWindowEndTime. The end time must be later than the start time by at least 30 minutes. Cross-day windows are not supported. After the task meets the cutover conditions, the cutover is performed only within the specified window.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12:00:00</para>
        /// </summary>
        [NameInMap("CutoverWindowStartTime")]
        [Validation(Required=false)]
        public string CutoverWindowStartTime { get; set; }

        /// <summary>
        /// <para>The task details ID of the lock-free structure change SQL statement. Pass this parameter as a numeric string. You can call ListDBTaskSQLJobDetail to obtain this parameter. This parameter is the same as the JobDetailId in GetOnlineDDLProgress.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15***</para>
        /// </summary>
        [NameInMap("JobDetailId")]
        [Validation(Required=false)]
        public string JobDetailId { get; set; }

        /// <summary>
        /// <para>The DMS tenant ID. You can view the tenant information by clicking the avatar in the upper-right corner of the DMS console. If this parameter is not specified, the default tenant to which the current caller belongs is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
