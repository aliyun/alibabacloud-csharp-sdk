// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitMediaCensorJobRequest : TeaModel {
        /// <summary>
        /// <para>The string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hello world</para>
        /// </summary>
        [NameInMap("Barrages")]
        [Validation(Required=false)]
        public string Barrages { get; set; }

        /// <summary>
        /// <para>The OSS files of cover images. You can obtain the files from <b>ApsaraVideo Media Processing console</b> &gt; <b>Media Management</b> &gt; <b>Media Library</b>. A maximum of five cover images are supported. This is a JSON array.</para>
        /// <list type="bullet">
        /// <item><description><para>Bucket: The name of the OSS bucket for the input file.</para>
        /// </description></item>
        /// <item><description><para>Location: The OSS region, which must be the same as the region of the ApsaraVideo Media Processing service.</para>
        /// </description></item>
        /// <item><description><para>Object: The OSS object to be moderated.</para>
        /// <remarks>
        /// <para>The Object value cannot start with a forward slash (/). Otherwise, the API call fails.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Bucket&quot;:&quot;example-bucket-<b><b>&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;example-</b></b>.jpeg&quot;}]</para>
        /// </summary>
        [NameInMap("CoverImages")]
        [Validation(Required=false)]
        public string CoverImages { get; set; }

        /// <summary>
        /// <para>The video description. The maximum length is 128 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example description</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The URL of the video.</para>
        /// </summary>
        [NameInMap("ExternalUrl")]
        [Validation(Required=false)]
        public string ExternalUrl { get; set; }

        /// <summary>
        /// <para>The OSS address of the media file to be moderated. Video files and audio files are supported. You can obtain the address from <b>ApsaraVideo Media Processing console</b> &gt; <b>Media Management</b> &gt; <b>Media Library</b>. To moderate image files, use the <c>CoverImage</c> parameter. This is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Input</a>.</para>
        /// <list type="bullet">
        /// <item><description><para>Bucket: The name of the OSS bucket for the input file.</para>
        /// </description></item>
        /// <item><description><para>Location: The OSS region, which must be the same as the region of the ApsaraVideo Media Processing service.</para>
        /// </description></item>
        /// <item><description><para>Object: The OSS object to be moderated.</para>
        /// <remarks>
        /// <para>The Object value cannot start with a forward slash (/). Otherwise, the API call fails.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;example-bucket-<b><b>&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;example-</b></b>.flv&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The MPS queue ID, which is used to bindmessage notifications. You can obtain the ID from <b>ApsaraVideo Media Processing console</b> &gt; <b>Global Settings</b> &gt; <b>MPS Queue</b>. If you leave this parameter empty, the default MPS queue is used to run the task. The default MPS queue supports a concurrency of 10. To increase the concurrency, &lt;props=&quot;china&quot;&gt;<a href="https://selfservice.console.aliyun.com/ticket/category/mts/recommend/1186">submit a ticket</a>&lt;props=&quot;intl&quot;&gt;<a href="https://workorder-intl.console.aliyun.com/?spm=5176.12246746.top-nav.ditem-sub.35da7bbcitpQnr#/ticket/createIndex">submit a ticket</a>.</para>
        /// <remarks>
        /// <para>MPS queues can be created only in the backend. For related query and update operations, see <a href="https://help.aliyun.com/document_detail/188374.html">UpdatePipeline</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>b22c173cced04565b1f38f1ecc39****</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The video title. The maximum length is 64 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hello World</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The custom user data. The maximum length is 128 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UserDatatestid-001-****</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

        /// <summary>
        /// <para>The video moderation configuration and the OSS address for output snapshots. You can obtain the address from <b>ApsaraVideo Media Processing console</b> &gt; <b>Media Management</b> &gt; <b>Media Library</b>.</para>
        /// <para>JSON object.</para>
        /// <list type="bullet">
        /// <item><description><para>OutputFile:</para>
        /// <list type="bullet">
        /// <item><description>Bucket: The name of the OSS bucket for the output file.</description></item>
        /// <item><description>Location: The OSS region, which must be the same as the region of the ApsaraVideo Media Processing service.</description></item>
        /// <item><description>Object: The OSS object to be moderated. {Count} is the placeholder for the sequence number of captured frames.</description></item>
        /// </list>
        /// <para> The detailed moderation results are saved in the same folder as OutputFile, named {jobId}.output. For the specific field format of the output file, see <a href="https://help.aliyun.com/document_detail/609186.html">Content moderation result file fields</a>.</para>
        /// </description></item>
        /// <item><description><para>StoreVideoTimeline: Specifies whether to output a <c>{jobId}.video_timeline</c> file and store it in OSS. Set the value to true to output the file or false to skip the output. If you leave this parameter empty, the file is not output by default. For the file format, see <a href="https://help.aliyun.com/document_detail/91779.html">QueryMediaCensorJobDetail (videoTimeline example)</a>.</para>
        /// </description></item>
        /// <item><description><para>SaveType: The output mode. Set the value to abnormal to output only problematic frames, or all to output all frames.</para>
        /// </description></item>
        /// <item><description><para>Biztype: The moderation template. The default template is common. If you leave this parameter empty, common is used by default. To customize a moderation template, submit a ticket and then enter the user UID in this field.</para>
        /// </description></item>
        /// <item><description><para>Scene: The detection scenario. You can select detection scenarios. If you leave this parameter empty, terrorism and pornography detection are used by default. Available scenarios:</para>
        /// <list type="bullet">
        /// <item><description><para>porn: Pornography detection</para>
        /// </description></item>
        /// <item><description><para>terrorism: Terrorism detection</para>
        /// </description></item>
        /// <item><description><para>ad: Image and text violation detection</para>
        /// </description></item>
        /// <item><description><para>live: Undesirable scene detection</para>
        /// </description></item>
        /// <item><description><para>logo: Logo detection</para>
        /// </description></item>
        /// <item><description><para>audio: Audio anti-spam detection</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>For input files with audio tracks, the audio scenario performs audio moderation. Do not specify audio for input files without audio tracks.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Scenes&quot; : [&quot;porn&quot;], &quot;OutputFile&quot;:{&quot;Bucket&quot;: &quot;example-001&quot;,&quot;Location&quot;: &quot;oss-cn-hangzhou&quot;,&quot;Object&quot;: &quot;test/example-{Count}.jpg&quot;},&quot;SaveType&quot; : &quot;abnormal&quot;,&quot;BizType&quot;:&quot;common&quot;}</para>
        /// </summary>
        [NameInMap("VideoCensorConfig")]
        [Validation(Required=false)]
        public string VideoCensorConfig { get; set; }

    }

}
