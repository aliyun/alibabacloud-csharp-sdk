// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class SetCollaborationGroupBusinessScopeResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. Returns the string 200 upon success, or an error code to identify the cause upon failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The ID of the collaboration space, such as cg_123456.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cg_123456</para>
        /// </summary>
        [NameInMap("collaborationGroupId")]
        [Validation(Required=false)]
        public string CollaborationGroupId { get; set; }

        /// <summary>
        /// <para>The synchronization status of row and column permission mappings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MAPPED</para>
        /// </summary>
        [NameInMap("mappingStatus")]
        [Validation(Required=false)]
        public string MappingStatus { get; set; }

        /// <summary>
        /// <para>The description of the business execution result. Contains a description for the caller to locate the cause upon failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The tracking ID of the request, used to troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01900000-0000-7000-8000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The version of the business scope after saving.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("scopeVersion")]
        [Validation(Required=false)]
        public long? ScopeVersion { get; set; }

    }

}
