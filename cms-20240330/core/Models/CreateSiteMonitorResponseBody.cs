// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateSiteMonitorResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID of the API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>41E1B836-28DF-4732-9F2C-5A68BD11C204</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The information about the site monitoring task created in this request, including the task ID and task name.</para>
        /// </summary>
        [NameInMap("taskInfo")]
        [Validation(Required=false)]
        public CreateSiteMonitorResponseBodyTaskInfo TaskInfo { get; set; }
        public class CreateSiteMonitorResponseBodyTaskInfo : TeaModel {
            /// <summary>
            /// <para>The ID of the site monitoring task created in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>249383d4-4e16-4c2b-85a7-5ab6d6cd70cb</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The name of the site monitoring task created in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>homepage_probe</para>
            /// </summary>
            [NameInMap("taskName")]
            [Validation(Required=false)]
            public string TaskName { get; set; }

        }

    }

}
