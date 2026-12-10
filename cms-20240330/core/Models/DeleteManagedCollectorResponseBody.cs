// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DeleteManagedCollectorResponseBody : TeaModel {
        /// <summary>
        /// <para>The instance identity of the managed Collector. This value is returned by the create operation. Use the same instance identity for query, update, and delete operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mc-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("collectorId")]
        [Validation(Required=false)]
        public string CollectorId { get; set; }

        /// <summary>
        /// <para>The unique ID of the request, used to locate server-side requests and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The instance revision number, which indicates the instance change revision accepted by the control plane. When updating the instance, pass the current value obtained from the query to expectedVersion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("revision")]
        [Validation(Required=false)]
        public long? Revision { get; set; }

        /// <summary>
        /// <para>Instance status of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Creating: The instance is being created.</description></item>
        /// <item><description>Running: The instance is running.</description></item>
        /// <item><description>Updating: The instance is being updated.</description></item>
        /// <item><description>Failed: The instance failed.</description></item>
        /// <item><description>Deleting: The instance is being deleted.</description></item>
        /// <item><description>Deleted: The instance is deleted.
        /// Instance status returned after an operation is accepted does not indicate that the asynchronous deployment or cleanup is complete.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Deleting</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
