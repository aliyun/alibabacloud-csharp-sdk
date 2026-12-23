// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class GetKnowledgeBaseConfigurationResponseBody : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable the AI version summary for subsequent content updates. If this parameter was not configured historically, false is returned.</para>
        /// </summary>
        [NameInMap("changeRecordEnabled")]
        [Validation(Required=false)]
        public bool? ChangeRecordEnabled { get; set; }

        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. If the call fails, a specific business error code is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business ID of the root directory for the enterprise knowledge base. Subsequent configuration operations use this ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kb-example</para>
        /// </summary>
        [NameInMap("directoryId")]
        [Validation(Required=false)]
        public string DirectoryId { get; set; }

        /// <summary>
        /// <para>The response message. The value is success if the call is successful. If the call fails, this parameter describes the cause of the error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The digital employee association mode. A value of ALL indicates that the knowledge base is visible to all digital employees. A value of SPECIFIED indicates that the knowledge base is associated based on an explicit list. If ALL was not explicitly configured historically, SPECIFIED is returned. You cannot infer the mode solely based on whether the list is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SPECIFIED</para>
        /// </summary>
        [NameInMap("ooVisibilityMode")]
        [Validation(Required=false)]
        public string OoVisibilityMode { get; set; }

        /// <summary>
        /// <para>The internal names of the explicitly associated digital employees. The names are deduplicated and sorted. If the mode is ALL, an empty array is returned. If the mode is SPECIFIED, an empty array indicates that no employees are associated.</para>
        /// </summary>
        [NameInMap("operatingObjectNames")]
        [Validation(Required=false)]
        public List<string> OperatingObjectNames { get; set; }

        /// <summary>
        /// <para>The request tracking ID. You can use this ID to troubleshoot issues related to this call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
