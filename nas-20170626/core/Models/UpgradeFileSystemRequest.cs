// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.NAS20170626.Models
{
    public class UpgradeFileSystemRequest : TeaModel {
        /// <summary>
        /// <para>The capacity of the file system after the expansion.</para>
        /// <para>The new capacity must be greater than the original capacity of the file system. Unit: GiB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Capacity")]
        [Validation(Required=false)]
        public long? Capacity { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, and you must make sure that the value is unique among different requests.</para>
        /// <para>The client token can contain only ASCII characters and cannot exceed 64 characters in length. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">How to ensure idempotence</a>.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, the system automatically uses the RequestId of the API request as the client token. The RequestId of each API request may be different.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-42665544****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run on the request.</para>
        /// <para>A dry run checks whether the parameters are valid and whether resources are available. The system does not actually perform the operation or generate fees.</para>
        /// <para>Valid values:  </para>
        /// <list type="bullet">
        /// <item><description>true: performs a dry run. The system checks the required parameters, request format, service limits, and NAS resource availability. If the request fails the dry run, an error message is returned. If the request passes the dry run, the HTTP status code 200 is returned and the FileSystemId parameter is empty.  </description></item>
        /// <item><description>false (default): sends a normal request and directly creates the instance after the request passes the check.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The ID of the file system.</para>
        /// <list type="bullet">
        /// <item><description>Extreme NAS: The ID must start with <c>extreme-</c>, such as extreme-0015****.</description></item>
        /// <item><description>CPFS: The ID must start with <c>cpfs-</c>, such as cpfs-125487****.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>extreme-0015****</para>
        /// </summary>
        [NameInMap("FileSystemId")]
        [Validation(Required=false)]
        public string FileSystemId { get; set; }

        /// <summary>
        /// <para>The read cache capacity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11264</para>
        /// </summary>
        [NameInMap("ReadCacheCapacity")]
        [Validation(Required=false)]
        public long? ReadCacheCapacity { get; set; }

    }

}
