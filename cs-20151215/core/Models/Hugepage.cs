// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.CS20151215.Models
{
    public class Hugepage : TeaModel {
        /// <summary>
        /// <para>The amount of time that khugepaged waits before retrying after failing to allocate a large page. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>120000</para>
        /// </summary>
        [NameInMap("khugepagedAllocSleepMillisecs")]
        [Validation(Required=false)]
        public long? KhugepagedAllocSleepMillisecs { get; set; }

        /// <summary>
        /// <para>Specifies whether khugepaged is allowed to defragment memory when attempting to merge large pages. 0 indicates disabled, and 1 indicates enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("khugepagedDefrag")]
        [Validation(Required=false)]
        public long? KhugepagedDefrag { get; set; }

        /// <summary>
        /// <para>The number of memory pages that khugepaged scans in each cycle. Unit: pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4096</para>
        /// </summary>
        [NameInMap("khugepagedPagesToScan")]
        [Validation(Required=false)]
        public long? KhugepagedPagesToScan { get; set; }

        /// <summary>
        /// <para>The wait time between two scan cycles of khugepaged. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("khugepagedScanSleepMillisecs")]
        [Validation(Required=false)]
        public long? KhugepagedScanSleepMillisecs { get; set; }

        /// <summary>
        /// <para>The memory defragmentation policy used when allocating transparent huge pages. For example, <c>madvise</c> indicates that synchronous defragmentation is performed only on memory regions marked by applications with <c>MADV_HUGEPAGE</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>madvise</para>
        /// </summary>
        [NameInMap("transparentDefrag")]
        [Validation(Required=false)]
        public string TransparentDefrag { get; set; }

        /// <summary>
        /// <para>The enablement mode for transparent huge pages. For example, <c>always</c> indicates that transparent huge pages are enabled system-wide.</para>
        /// 
        /// <b>Example:</b>
        /// <para>always</para>
        /// </summary>
        [NameInMap("transparentEnabled")]
        [Validation(Required=false)]
        public string TransparentEnabled { get; set; }

    }

}
