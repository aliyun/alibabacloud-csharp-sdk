// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeGatewayFileStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. A status code of 200 indicates that the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The description of the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1EDBC004-6B1C-4511-ACF5-0B4875BA****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status of the file in the file share of the file gateway. The following values are returned:</para>
        /// <list type="bullet">
        /// <item><description>Not found: The file path does not exist.</description></item>
        /// <item><description>Clean: The file is synchronized.</description></item>
        /// <item><description>Waiting to upload: The file is waiting to be uploaded.</description></item>
        /// <item><description>Uploading: The file is being uploaded.</description></item>
        /// <item><description>Waiting to download: The file is waiting to be downloaded.</description></item>
        /// <item><description>Downloading: The file is being downloaded.</description></item>
        /// <item><description>Unknown status: The file status is unknown. We recommend that you retry the request.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Clean</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The result of the request. The following values are returned:</para>
        /// <list type="bullet">
        /// <item><description>true: The request was successful.</description></item>
        /// <item><description>false: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
