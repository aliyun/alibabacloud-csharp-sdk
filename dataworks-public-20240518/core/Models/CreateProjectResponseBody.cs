// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the newly created workspace. After this operation returns, pass this value as the <c>Id</c> to <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/GetProject">GetProject</a> and check <c>Project.Status</c> for the initialization result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para><b>[Deprecated]</b> The ID of the DataWorks workspace created in this request. Note: This field is deprecated. Use the Id field instead.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        [Obsolete]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The request ID. You can use this ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AFBB799F-8578-51C5-A766-E922EDB8XXXX</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
