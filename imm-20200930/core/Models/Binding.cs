// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class Binding : TeaModel {
        /// <summary>
        /// <para>The timestamp when the association between the dataset and the OSS bucket was created, in RFC3339Nano format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-06-29T14:50:13.011643661+08:00</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The name of the dataset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dataset001</para>
        /// </summary>
        [NameInMap("DatasetName")]
        [Validation(Required=false)]
        public string DatasetName { get; set; }

        /// <summary>
        /// <para>The scan type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>FullScanning: A full scan is in progress.</description></item>
        /// <item><description>IncrementalScanning: An incremental scan is in progress.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FullScanning</para>
        /// </summary>
        [NameInMap("Phase")]
        [Validation(Required=false)]
        public string Phase { get; set; }

        /// <summary>
        /// <para>The name of the project.</para>
        /// 
        /// <b>Example:</b>
        /// <para>immtest</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>Reason</para>
        /// 
        /// <b>Example:</b>
        /// <para>Suspended</para>
        /// </summary>
        [NameInMap("Reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>The state of the association between the dataset and the OSS bucket. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Ready: The association is being prepared after creation.</description></item>
        /// <item><description>Stopped: The association is suspended.</description></item>
        /// <item><description>Running: The association is running.</description></item>
        /// <item><description>Retrying: The association creation is being retried.</description></item>
        /// <item><description>Failed: The association failed to be created.</description></item>
        /// <item><description>Deleted: The association is deleted.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The URI of the Object Storage Service (OSS) bucket associated with the dataset.</para>
        /// <para>The OSS bucket URI is in the <c>oss://${bucketname}</c> format, where <c>bucketname</c> is the name of the OSS bucket that resides in the same region as the current project.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://examplebucket</para>
        /// </summary>
        [NameInMap("URI")]
        [Validation(Required=false)]
        public string URI { get; set; }

        /// <summary>
        /// <para>The timestamp when the association between the dataset and the OSS bucket was updated, in RFC3339Nano format.</para>
        /// <remarks>
        /// <para>After an association is created, if it has not been suspended or restarted, the update timestamp is the same as the creation timestamp.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2021-06-29T14:50:13.011643661+08:00</para>
        /// </summary>
        [NameInMap("UpdateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

    }

}
