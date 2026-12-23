// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class TargetImage : TeaModel {
        /// <summary>
        /// <para>The list of animated image processing configurations.</para>
        /// </summary>
        [NameInMap("Animations")]
        [Validation(Required=false)]
        public List<TargetImageAnimations> Animations { get; set; }
        public class TargetImageAnimations : TeaModel {
            /// <summary>
            /// <para>The format of the output animated image. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>gif</description></item>
            /// <item><description>webp</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gif</para>
            /// </summary>
            [NameInMap("Format")]
            [Validation(Required=false)]
            public string Format { get; set; }

            /// <summary>
            /// <para>The frame rate of the animated image. You can use this parameter together with the Interval parameter to speed up or slow down the animated image.</para>
            /// 
            /// <b>Example:</b>
            /// <para>25</para>
            /// </summary>
            [NameInMap("FrameRate")]
            [Validation(Required=false)]
            public double? FrameRate { get; set; }

            /// <summary>
            /// <para>The height of the animated image. By default, the original height is retained. The meaning varies based on whether the value is an integer or a decimal:</para>
            /// <list type="bullet">
            /// <item><description>Integer: the pixel value, in pixels (px). Valid values: [1,4096].</description></item>
            /// <item><description>Decimal: the ratio relative to the height of the output image resolution. Valid values: (0,1).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>960</para>
            /// </summary>
            [NameInMap("Height")]
            [Validation(Required=false)]
            public double? Height { get; set; }

            /// <summary>
            /// <para>The frame extraction interval, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.5</para>
            /// </summary>
            [NameInMap("Interval")]
            [Validation(Required=false)]
            public double? Interval { get; set; }

            /// <summary>
            /// <para>The number of frames to extract. A value of 0 indicates that frames are extracted until the end of the video. Default value: 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Number")]
            [Validation(Required=false)]
            public int? Number { get; set; }

            /// <summary>
            /// <para>The scaling mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>stretch (default): stretches the image to fill the area.</para>
            /// </description></item>
            /// <item><description><para>crop: scales and crops the image.</para>
            /// </description></item>
            /// <item><description><para>fill: scales the image and retains black borders.</para>
            /// </description></item>
            /// <item><description><para>fit: scales the image without retaining black borders.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>crop</para>
            /// </summary>
            [NameInMap("ScaleType")]
            [Validation(Required=false)]
            public string ScaleType { get; set; }

            /// <summary>
            /// <para>The start time for extracting frames for the animated image, in seconds. Default value: 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public double? StartTime { get; set; }

            /// <summary>
            /// <para>The OSS URL where the animated image is saved.</para>
            /// <para>The URL format is oss://bucket/object, where bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the full path of the file including the file name extension.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/animations</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

            /// <summary>
            /// <para>The width of the animated image. By default, the original width is retained. The meaning varies based on whether the value is an integer or a decimal:</para>
            /// <list type="bullet">
            /// <item><description>Integer: the pixel value, in pixels (px). Valid values: [1,4096].</description></item>
            /// <item><description>Decimal: the ratio relative to the width of the output image resolution. Valid values: (0,1).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1280</para>
            /// </summary>
            [NameInMap("Width")]
            [Validation(Required=false)]
            public double? Width { get; set; }

        }

        /// <summary>
        /// <para>The list of snapshot processing configurations.</para>
        /// </summary>
        [NameInMap("Snapshots")]
        [Validation(Required=false)]
        public List<TargetImageSnapshots> Snapshots { get; set; }
        public class TargetImageSnapshots : TeaModel {
            /// <summary>
            /// <para>The format of the snapshots. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>jpg</para>
            /// </description></item>
            /// <item><description><para>png</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>jpg</para>
            /// </summary>
            [NameInMap("Format")]
            [Validation(Required=false)]
            public string Format { get; set; }

            /// <summary>
            /// <para>The height of the image. By default, the height of the source video is retained. The meaning varies based on whether the value is an integer or a decimal:</para>
            /// <list type="bullet">
            /// <item><description><para>Integer: the pixel value, in pixels (px). Valid values: [1,4096].</para>
            /// </description></item>
            /// <item><description><para>Decimal: the ratio relative to the height of the output image resolution. Valid values: (0,1).</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>960</para>
            /// </summary>
            [NameInMap("Height")]
            [Validation(Required=false)]
            public double? Height { get; set; }

            /// <summary>
            /// <para>The time interval for extracting video snapshots, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.5</para>
            /// </summary>
            [NameInMap("Interval")]
            [Validation(Required=false)]
            public double? Interval { get; set; }

            /// <summary>
            /// <para>The snapshot extraction mode for sprite sub-images. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>interval (default): the fixed time interval mode. The snapshot interval is determined by the Interval parameter.</description></item>
            /// <item><description>keyframe: the keyframe mode. Only IDR frames in the source video are extracted. In this mode, the Interval parameter is invalid.</description></item>
            /// <item><description>average: the average mode. Snapshots are extracted at uniform time intervals based on the Number parameter. In this mode, the Interval parameter is invalid.</description></item>
            /// <item><description>dhash: the dhash mode. Based on the Number parameter, this mode extracts the top N frames whose content changes exceed the Threshold parameter on the basis of fixed time interval snapshot extraction.<remarks>
            /// <para>If the Number parameter is set to 0, all frames whose content changes exceed the Threshold parameter are extracted.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>interval</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The number of snapshots to extract. Default value: 0, which indicates that snapshots are extracted until the end of the video.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Number")]
            [Validation(Required=false)]
            public int? Number { get; set; }

            /// <summary>
            /// <para>The scaling mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>stretch (default): stretches the image to fill the area.</para>
            /// </description></item>
            /// <item><description><para>crop: scales and crops the image.</para>
            /// </description></item>
            /// <item><description><para>fill: scales the image and retains black borders.</para>
            /// </description></item>
            /// <item><description><para>fit: scales the image without retaining black borders.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>crop</para>
            /// </summary>
            [NameInMap("ScaleType")]
            [Validation(Required=false)]
            public string ScaleType { get; set; }

            /// <summary>
            /// <para>The start time for extracting video snapshots, in seconds. Default value: 0, which indicates that the extraction starts from the beginning of the video.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public double? StartTime { get; set; }

            /// <summary>
            /// <para>The snapshot extraction threshold. A larger value results in fewer extracted snapshots. Valid values: 0 to 100. Default value: 0.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is valid only when the dhash snapshot extraction mode is used.</description></item>
            /// <item><description>The dhash mode is sensitive to the threshold. Set this parameter to 25 or less and adjust it based on the specific scenario.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Threshold")]
            [Validation(Required=false)]
            public int? Threshold { get; set; }

            /// <summary>
            /// <para>The OSS URL where the snapshots are saved.</para>
            /// <para>The URL format is oss://bucket/object, where bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the full path of the file including the file name extension.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/snapshots</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

            /// <summary>
            /// <para>The width of the image. By default, the width of the source video is retained. The meaning varies based on whether the value is an integer or a decimal:</para>
            /// <list type="bullet">
            /// <item><description><para>Integer: the pixel value, in pixels (px). Valid values: [1,4096].</para>
            /// </description></item>
            /// <item><description><para>Decimal: the ratio relative to the width of the output image resolution. Valid values: (0,1).</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1280</para>
            /// </summary>
            [NameInMap("Width")]
            [Validation(Required=false)]
            public double? Width { get; set; }

        }

        /// <summary>
        /// <para>The sprite processing list.</para>
        /// </summary>
        [NameInMap("Sprites")]
        [Validation(Required=false)]
        public List<TargetImageSprites> Sprites { get; set; }
        public class TargetImageSprites : TeaModel {
            /// <summary>
            /// <para>The format of the sprite. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>jpg</para>
            /// </description></item>
            /// <item><description><para>png</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>jpg</para>
            /// </summary>
            [NameInMap("Format")]
            [Validation(Required=false)]
            public string Format { get; set; }

            /// <summary>
            /// <para>The time interval for extracting video snapshots, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Interval")]
            [Validation(Required=false)]
            public double? Interval { get; set; }

            /// <summary>
            /// <para>The margin between the sub-images and the edge of the sprite. Default value: 2.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Margin")]
            [Validation(Required=false)]
            public int? Margin { get; set; }

            /// <summary>
            /// <para>The snapshot extraction mode for sprite sub-images. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>interval (default): the fixed time interval mode. The snapshot interval is determined by the Interval parameter.</description></item>
            /// <item><description>keyframe: the keyframe mode. Only IDR frames in the source video are extracted. In this mode, the Interval parameter is invalid.</description></item>
            /// <item><description>average: the average mode. Snapshots are extracted at uniform time intervals based on the Number parameter. In this mode, the Interval parameter is invalid.</description></item>
            /// <item><description>dhash: the dhash mode. Based on the Number parameter, this mode extracts the top N frames whose content changes exceed the Threshold parameter on the basis of fixed time interval snapshot extraction.<remarks>
            /// <para>If the Number parameter is set to 0, all frames whose content changes exceed the Threshold parameter are extracted.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>interval</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The number of sub-images. Default value: 0, which indicates that snapshots are extracted until the end of the video.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Number")]
            [Validation(Required=false)]
            public int? Number { get; set; }

            /// <summary>
            /// <para>The spacing between sub-images. Default value: 2.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Pad")]
            [Validation(Required=false)]
            public int? Pad { get; set; }

            /// <summary>
            /// <para>The height of a single image. Default value: 1. The meaning varies based on whether the value is an integer or a decimal:</para>
            /// <list type="bullet">
            /// <item><description><para>Integer: the pixel value, in pixels (px). Valid values: (1,4096).</para>
            /// </description></item>
            /// <item><description><para>Decimal: the ratio relative to the height of the output video resolution. Valid values: (0,1].</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>960</para>
            /// </summary>
            [NameInMap("ScaleHeight")]
            [Validation(Required=false)]
            public float? ScaleHeight { get; set; }

            /// <summary>
            /// <para>The scaling mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>stretch (default): stretches the image to fill the area.</para>
            /// </description></item>
            /// <item><description><para>crop: scales and crops the image.</para>
            /// </description></item>
            /// <item><description><para>fill: scales the image and retains black borders.</para>
            /// </description></item>
            /// <item><description><para>fit: scales the image without retaining black borders.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>crop</para>
            /// </summary>
            [NameInMap("ScaleType")]
            [Validation(Required=false)]
            public string ScaleType { get; set; }

            /// <summary>
            /// <para>The width of a single image. Default value: 1. The meaning varies based on whether the value is an integer or a decimal:</para>
            /// <list type="bullet">
            /// <item><description><para>Integer: the pixel value, in pixels (px). Valid values: (1,4096).</para>
            /// </description></item>
            /// <item><description><para>Decimal: the ratio relative to the width of the output video resolution. Valid values: (0,1].</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1280</para>
            /// </summary>
            [NameInMap("ScaleWidth")]
            [Validation(Required=false)]
            public float? ScaleWidth { get; set; }

            /// <summary>
            /// <para>The start time for extracting video snapshots, in seconds. Default value: 0, which indicates that the extraction starts from the beginning of the video.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public double? StartTime { get; set; }

            /// <summary>
            /// <para>The snapshot extraction threshold. A larger value results in fewer extracted snapshots. Valid values: 0 to 100. Default value: 0.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is valid only when the dhash snapshot extraction mode is used.</description></item>
            /// <item><description>The dhash mode is sensitive to the threshold. Set this parameter to 25 or less and adjust it based on the specific scenario.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Threshold")]
            [Validation(Required=false)]
            public int? Threshold { get; set; }

            /// <summary>
            /// <para>The number of images contained in each column. Default value: 6.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("TileHeight")]
            [Validation(Required=false)]
            public int? TileHeight { get; set; }

            /// <summary>
            /// <para>The number of images contained in each row. Default value: 6.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("TileWidth")]
            [Validation(Required=false)]
            public int? TileWidth { get; set; }

            /// <summary>
            /// <para>The OSS URL where the sprite is saved.</para>
            /// <para>The URL format is oss://bucket/object, where bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the full path of the file including the file name extension.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/sprites</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

        }

    }

}
