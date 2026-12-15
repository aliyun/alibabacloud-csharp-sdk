// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220926.Models
{
    public class UpdateAiAppScanStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of failed application IDs.</para>
        /// </summary>
        [NameInMap("FailedAppIds")]
        [Validation(Required=false)]
        public List<string> FailedAppIds { get; set; }

        /// <summary>
        /// <para>The ID assigned by the backend to uniquely identify a request. You can use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAA-BBBB-CCCCC-DDDD-EEEEEEEE****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SUCCESS: Succeeded.</description></item>
        /// <item><description>PARTIAL_SUCCESS: Partially succeeded.</description></item>
        /// <item><description>FAILED: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The list of successful application IDs.</para>
        /// </summary>
        [NameInMap("SuccessAppIds")]
        [Validation(Required=false)]
        public List<string> SuccessAppIds { get; set; }

    }

}
