// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class LogInfo : TeaModel {
        /// <summary>
        /// <para>The text content of the log.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Network is under initialization...</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The ID of the log, which is used to retrieve the related context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4|xxxxxx|x|x%xxxxxx-x</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>Indicates whether the log is truncated. A value of true indicates that the log is truncated. A value of false indicates that the log is not truncated.</para>
        /// </summary>
        [NameInMap("IsTruncated")]
        [Validation(Required=false)]
        public bool? IsTruncated { get; set; }

        /// <summary>
        /// <para>The ID of the pod to which the log belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlcxxxxx-master-0</para>
        /// </summary>
        [NameInMap("PodId")]
        [Validation(Required=false)]
        public string PodId { get; set; }

        /// <summary>
        /// <para>The UID of the pod to which the log belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>94a7cc7c-xxxx-xxxxx-xxxx-xxxxxx</para>
        /// </summary>
        [NameInMap("PodUid")]
        [Validation(Required=false)]
        public string PodUid { get; set; }

        /// <summary>
        /// <para>The source of the log.</para>
        /// 
        /// <b>Example:</b>
        /// <para>stderr</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The timestamp of the log in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-11-21T02:59:42Z</para>
        /// </summary>
        [NameInMap("Time")]
        [Validation(Required=false)]
        public string Time { get; set; }

    }

}
