// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetDataCorrectTaskDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The execution details of the change task.</para>
        /// </summary>
        [NameInMap("DataCorrectTaskDetail")]
        [Validation(Required=false)]
        public GetDataCorrectTaskDetailResponseBodyDataCorrectTaskDetail DataCorrectTaskDetail { get; set; }
        public class GetDataCorrectTaskDetailResponseBodyDataCorrectTaskDetail : TeaModel {
            /// <summary>
            /// <para>The number of affected rows.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ActualAffectRows")]
            [Validation(Required=false)]
            public long? ActualAffectRows { get; set; }

            /// <summary>
            /// <para>The time when the task was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-03-05 15:08:55</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The ID of the SQL task group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234235</para>
            /// </summary>
            [NameInMap("DBTaskGroupId")]
            [Validation(Required=false)]
            public long? DBTaskGroupId { get; set; }

            /// <summary>
            /// <para>The status of the SQL task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>INIT</b>: The task is initialized.</description></item>
            /// <item><description><b>PENDING</b>: The task is waiting to be fetched.</description></item>
            /// <item><description><b>BE_SCHEDULED</b>: The task is waiting to be scheduled.</description></item>
            /// <item><description><b>FAIL</b>: The task failed.</description></item>
            /// <item><description><b>SUCCESS</b>: The task succeeded.</description></item>
            /// <item><description><b>PAUSE</b>: The task is paused.</description></item>
            /// <item><description><b>DELETE</b>: The task is deleted.</description></item>
            /// <item><description><b>RUNNING</b>: The task is running.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("jobStatus")]
            [Validation(Required=false)]
            public string JobStatus { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B5FD0BC8-2D90-4478-B8EC-A0E92E0B1773</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
